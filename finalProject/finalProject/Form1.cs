using System;
using System.Windows.Forms;
using System.Linq; 
using System.Collections.Generic; 
using System.Drawing; 
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace finalProject
{
    public partial class Form1 : Form
    {

        private University university = Program.Uni;

        private Student student; // משתנה סטודנט


        private bool isEditingFavorites = false; // מצב עריכה של מועדפים
        private List<Message> currentMessages; // רשימת הודעות מוצגות


        public Form1(Student student)
        {
            InitializeComponent();
            this.student = student;
        }


        private void Form1_Load(object sender, EventArgs e)
        {

            comboBoxSearchType.Items.AddRange(new string[] { "שם", "מספר מזהה", "סוג" });
            comboBoxSearchType.SelectedIndex = 0;
            currentMessages = student.Messages.ToList();
            UpdateMessagesUI(currentMessages);

            // הצגת פרטי הסטודנט
            NameStudent.Text = student.FirstName;
            Namestudent2.Text = student.LastName;
            IdStudent.Text = student.Id;
            ageStudent.Text = student.GetAge().ToString();
            gmailStudent.Text = student.Email;
            creditStudent.Text = student.CurrentCredits.ToString();
            studentPicture.Image = student.Photo;

            // הצגת קורסים
            coursesListBox.Items.Clear();
            foreach (Course course in student.GetMyCourses())
            {
                coursesListBox.Items.Add(course.Name);
            }

            SortByDateButton.Click += SortByDateButton_Click;
            SortByFavoriteButton.Click += SortByFavoriteButton_Click;
            SortBySenderTypeButton.Click += SortBySenderTypeButton_Click;
            darkModeCheckBox.CheckedChanged += SettingsChanged;
            textSizeTrackBar.Scroll += textSizeTrackBar_Scroll;
            colorPickerButton.Click += colorPickerButton_Click;
            Editbutton.Click += Editbutton_Click;
            PictureNew.Click += PictureNew_Click;
            SendMessageButton.Click += SendMessageButton_Click;


        }
        private void SendMessageButton_Click(object sender, EventArgs e)
        {
            if (SearchResults.SelectedItem == null)
            {
                MessageBox.Show("יש לבחור אדם מהרשימה כדי לשלוח לו הודעה.");
                return;
            }

            string selectedLine = SearchResults.SelectedItem.ToString();
            string[] parts = selectedLine.Split('|');
            if (parts.Length < 3)
            {
                MessageBox.Show("שגיאה בפענוח פרטי האדם.");
                return;
            }

            string fullName = parts[0].Trim();
            string recipientType = parts[2].Trim();

            string[] nameParts = fullName.Split(' ');
            if (nameParts.Length < 2)
            {
                MessageBox.Show("שם לא תקין.");
                return;
            }

            string firstName = nameParts[0].Trim();
            string lastName = nameParts[1].Trim();

            string messageContent = Microsoft.VisualBasic.Interaction.InputBox(
                $"הקלד/י את ההודעה ל-{fullName}:",
                "שליחת הודעה", "");

            if (!string.IsNullOrWhiteSpace(messageContent))
            {
                Message newMessage = new Message("Student", student.FirstName + " " + student.LastName, messageContent);

                bool found = false;

                if (recipientType == "Student")
                {
                    var s = Program.Uni.Students.FirstOrDefault(s => s.FirstName == firstName && s.LastName == lastName);
                    if (s != null) { s.Messages.Add(newMessage); found = true; }
                }
                else if (recipientType == "TA")
                {
                    var ta = Program.Uni.TAs.FirstOrDefault(t => t.FirstName == firstName && t.LastName == lastName);
                    if (ta != null) { ta.Messages.Add(newMessage); found = true; }
                }
                else if (recipientType == "Lecturer")
                {
                    var l = Program.Uni.Lecturers.FirstOrDefault(l => l.FirstName == firstName && l.LastName == lastName);
                    if (l != null) { l.Messages.Add(newMessage); found = true; }
                }
                else if (recipientType == "HeadOfDepartment")
                {
                    var h = Program.Uni.Heads.FirstOrDefault(h => h.FirstName == firstName && h.LastName == lastName);
                    if (h != null) { h.Messages.Add(newMessage); found = true; }
                }

                if (found)
                {
                    MessageBox.Show("ההודעה נשלחה בהצלחה!");
                    Program.Uni.SaveAll();
                }
                else MessageBox.Show("הנמען לא נמצא.");
            }
        }


        private void UpdateMessagesUI(List<Message> messages)
        {
            
            messages = messages?.Where(m => m != null).ToList() ?? new List<Message>();
            currentMessages = messages;

            // הצגת הודעות מועדפות בלבד 
            MessageStar.Items.Clear();
            foreach (var msg in messages.Where(m => m.IsFavorite))
            {
                MessageStar.Items.Add("* " + msg.ToShow()); // מציג כוכב ליד תוכן ההודעה
            }

            // הצגת כל ההודעות ברשימה
            MessageRegular.Items.Clear();
            foreach (var msg in messages)
            {
                string displayText = msg.IsFavorite ? "* " + msg.ToShow() : msg.ToShow();
                MessageRegular.Items.Add(displayText);
            }

            FavoriteSelector.Items.Clear();
            foreach (var msg in messages)
            {
                FavoriteSelector.Items.Add(msg.Content, msg.IsFavorite);
            }

            FavoriteSelector.Visible = isEditingFavorites;
            EditFavoritesButton.Visible = true;
        }



        private void EditFavoritesButton_Click(object sender, EventArgs e)
        {
            isEditingFavorites = !isEditingFavorites;
            EditFavoritesButton.Text = isEditingFavorites ? "Save favs" : "Change favs";

            if (!isEditingFavorites)
            {
                // שמירה של הערכים המעודכנים
                for (int i = 0; i < FavoriteSelector.Items.Count; i++)
                {
                    string content = FavoriteSelector.Items[i].ToString();
                    bool isChecked = FavoriteSelector.GetItemChecked(i);

                    var msg = student.Messages.FirstOrDefault(m => m.Content == content);
                    if (msg != null)
                        msg.IsFavorite = isChecked;
                }
            }

            UpdateMessagesUI(student.Messages);
        }
        private void SortByDateButton_Click(object sender, EventArgs e)
        {
            var sorted = student.Messages.OrderByDescending(m => m.Date).ToList();
            UpdateMessagesUI(sorted);
        }

        private void SortByFavoriteButton_Click(object sender, EventArgs e)
        {
            var sorted = student.Messages.OrderByDescending(m => m.IsFavorite).ThenByDescending(m => m.Date).ToList();
            UpdateMessagesUI(sorted);
        }

        private void SortBySenderTypeButton_Click(object sender, EventArgs e)
        {
            List<string> priority = new List<string> { "HeadOfDepartment", "Lecturer", "TA", "Student" };
            var sorted = student.Messages.OrderBy(m => priority.IndexOf(m.SenderType)).ThenByDescending(m => m.Date).ToList();
            UpdateMessagesUI(sorted);
        }



        private bool isEditing = false; // האם במצב עריכה

        private void Editbutton_Click(object sender, EventArgs e)
        {
            isEditing = !isEditing;

            NameStudent.ReadOnly = !isEditing;
            Namestudent2.ReadOnly = !isEditing;
            IdStudent.ReadOnly = !isEditing;
            gmailStudent.ReadOnly = !isEditing;

            Editbutton.Text = isEditing ? "Save" : "Edit";

            if (!isEditing)
            {
                student.FirstName = NameStudent.Text;
                student.LastName = Namestudent2.Text;
                student.Id = IdStudent.Text;
                student.Email = gmailStudent.Text;
            }
        }


        private Image pendingPhoto = null;
        private bool isEditingPicture = false;

        private void PictureNew_Click(object sender, EventArgs e)
        {
            if (!isEditingPicture)
            {
                OpenFileDialog ofd = new OpenFileDialog();
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pendingPhoto = Image.FromFile(ofd.FileName);
                    studentPicture.Image = pendingPhoto;
                    PictureNew.Text = "Save pic";
                    isEditingPicture = true;
                }
            }
            else
            {
                if (pendingPhoto != null)
                {
                    student.Photo = pendingPhoto;
                    pendingPhoto = null;
                }
                PictureNew.Text = "Change pic";
                isEditingPicture = false;
            }
        }
        // חיפוש אנשים
        private void SearchButton_Click(object sender, EventArgs e)
        {
            string query = SearchBox.Text.ToLower();
            if (comboBoxSearchType.SelectedItem == null)
            {
                MessageBox.Show("בחרי סוג חיפוש מהתיבה הנפתחת.");
                return;
            }

            string searchType = comboBoxSearchType.SelectedItem.ToString();
            SearchResults.Items.Clear();

            foreach (Person p in university.AllUsers)
            {
                string fullName = p.FirstName + " " + p.LastName;
                string type = p.GetType().Name;
                string id = (p is Student s) ? s.Id : null;

                bool match = false;
                if (searchType == "שם")
                    match = fullName.ToLower().Contains(query);
                else if (searchType == "מספר מזהה" && id != null)
                    match = id.ToLower().Contains(query);
                else if (searchType == "סוג")
                    match = type.ToLower().Contains(query);

                if (match)
                    SearchResults.Items.Add($"{fullName} | {p.Email} | {type}");
            }

            if (SearchResults.Items.Count == 0)
                SearchResults.Items.Add("לא נמצאו תוצאות.");
        }
        private void SettingsChanged(object sender, EventArgs e)
        {
            if (darkModeCheckBox.Checked)
                this.BackColor = Color.FromArgb(30, 30, 30); // רקע כהה
            else
                this.BackColor = SystemColors.Control; // רקע רגיל
        }
        private void textSizeTrackBar_Scroll(object sender, EventArgs e)
        {
            // קבלת הגודל החדש של הטקסט מתוך הסליידר
            float newSize = textSizeTrackBar.Value;

            // אם המשתמש בחר ערך קטן מ-1, נוודא שהגודל לא קטן מאחד (הגנה על קריסה)
            if (newSize < 1)
                newSize = 1;

            // יצירת גופן חדש לפי הגודל שנבחר
            Font newFont = new Font(this.Font.FontFamily, newSize);

            // אם נבחר צבע בתיבת הצבעים (ColorDialog), נעדכן את צבע וגודל הטקסט לכל הפקדים בטופס
            if (colorDialog1.Color != Color.Empty)
            {
                foreach (Control ctrl in this.Controls)
                {
                    ctrl.ForeColor = colorDialog1.Color; // עדכון צבע הטקסט
                    ctrl.Font = newFont; // עדכון גודל הטקסט
                }
            }
            else // אם לא נבחר צבע מעדכן רק את טקסט
            {
                foreach (Control ctrl in this.Controls)
                {
                    ctrl.Font = newFont; // עדכון גודל הטקסט בלבד
                }
            }
        }



        private void colorPickerButton_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                foreach (Control ctrl in this.Controls)
                {
                    ctrl.ForeColor = colorDialog1.Color;
                }
            }
        }        
    }
}