using System;
using System.Collections.Generic;
using System.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;
using Microsoft.VisualBasic;


namespace finalProject
{
    public partial class LecturerForm : Form
    {
        private University university = Program.Uni;

        private Lecturer lec;
        public LecturerForm(Lecturer lec)
        {
            InitializeComponent();
            this.lec = lec;
        }

        private void LecturerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private bool isEditingFavorites = false; // מצב עריכה של מועדפים
        private bool isEditing = false; // האם במצב עריכת פרטים אישיים
        private Image pendingPhoto = null;
        private bool isEditingPicture = false;

        private void LecturerForm_Load(object sender, EventArgs e)
        {
            //מילוי הרשימות
            FillCoursesList();
            FillstudensList();

            // הצגת פרטים אישיים בטופס
            NameLecturer.Text = lec.FirstName;
            NameLecturer2.Text = lec.LastName;
            IdLecturer.Text = lec.Id;
            ageLecturer.Text = lec.GetAge().ToString();
            gmailLecturer.Text = lec.Email;
            LecturerPicture.Image = lec.Photo;
            empID.Text = lec.EmployeeNumber;
            star.Text = lec.Stars.ToString();


            // אתחול תיבת סוג חיפוש
            comboBoxSearchType.Items.AddRange(new[] { "שם", "מספר מזהה", "סוג" });
            comboBoxSearchType.SelectedIndex = 0;

            // הצגת הודעות
            lec.Messages = lec.Messages.ToList();
            UpdateMessagesUI(lec.Messages);




            SortByDateButton.Click += SortByDateButton_Click;
            SortByFavoriteButton.Click += SortByFavoriteButton_Click;
            SortBySenderTypeButton.Click += SortBySenderTypeButton_Click;
            darkModeCheckBox.CheckedChanged += SettingsChanged;
            textSizeTrackBar.Scroll += textSizeTrackBar_Scroll;
            colorPickerButton.Click += colorPickerButton_Click;
            Editbutton.Click += Editbutton_Click;
            PictureNew.Click += PictureNew_Click;
            EditFavoritesButton.Click += EditFavoritesButton_Click;
            SearchButton.Click += SearchButton_Click;
            SendMessageButton.Click += SendMessageButton_Click;
        }

        //שליחת הודעות
        private void SendMessageButton_Click(object sender, EventArgs e)
        {
            //בדיקת תקינות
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

            //לוקחים את הפרטים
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

            //תוכן ההודעה
            string messageContent = Microsoft.VisualBasic.Interaction.InputBox(
                $"כתוב/כתבי הודעה ל-{fullName}:",
                "שליחת הודעה", "");

            if (!string.IsNullOrWhiteSpace(messageContent))
            {
                Message newMessage = new Message("Lecturer", lec.FirstName + " " + lec.LastName, messageContent);

                bool found = false; 

                //בודקים מה הסוג של הנמען ומוסיפים את ההודעה לרשימת ההודעות שלו
                if (recipientType == "Student")
                {
                    var s = Program.Uni.Students.FirstOrDefault(s => s.FirstName == firstName && s.LastName == lastName);
                    if (s != null) { s.Messages.Add(newMessage); found = true; }
                }
                else if (recipientType == "TA")
                {
                    var t = Program.Uni.TAs.FirstOrDefault(t => t.FirstName == firstName && t.LastName == lastName);
                    if (t != null) { t.Messages.Add(newMessage); found = true; }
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


        /// ----------- סידור ההודעות ---------

        private void UpdateMessagesUI(List<Message> messages)
        {
            lec.Messages = messages;

            // הצגת הודעות מועדפות בלבד 
            MessageStar.Items.Clear();
            foreach (var msg in messages.Where(m => m.IsFavorite))
            {
                MessageStar.Items.Add("* " + msg.ToShow()); //  מציג כוכב ליד תוכן ההודעה
            }

            //  הצגת כל ההודעות ברשימת 
            MessageRegular.Items.Clear();
            foreach (var msg in messages)
            {
                string displayText = msg.IsFavorite ? "* " + msg.ToShow() : msg.ToShow();// מציג כוכב ליד תוכן ההודעה רק אם זאת הודעה מועדפת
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

                    var msg = lec.Messages.FirstOrDefault(m => m.Content == content);
                    if (msg != null)
                        msg.IsFavorite = isChecked;
                }
            }

            UpdateMessagesUI(lec.Messages);
        }
        private void SortByDateButton_Click(object sender, EventArgs e)
        {
            var sorted = lec.Messages.OrderByDescending(m => m.Date).ToList();
            UpdateMessagesUI(sorted);
        }

        private void SortByFavoriteButton_Click(object sender, EventArgs e)
        {
            var sorted = lec.Messages.OrderByDescending(m => m.IsFavorite).ThenByDescending(m => m.Date).ToList();
            UpdateMessagesUI(sorted);
        }

        private void SortBySenderTypeButton_Click(object sender, EventArgs e)
        {
            List<string> priority = new List<string> { "HeadOfDepartment", "Lecturer", "TA", "Student" };
            var sorted = lec.Messages.OrderBy(m => priority.IndexOf(m.SenderType)).ThenByDescending(m => m.Date).ToList();
            UpdateMessagesUI(sorted);
        }

        private void Editbutton_Click(object sender, EventArgs e)
        {
            isEditing = !isEditing;

            NameLecturer.ReadOnly = !isEditing;
            NameLecturer2.ReadOnly = !isEditing;
            IdLecturer.ReadOnly = !isEditing;
            gmailLecturer.ReadOnly = !isEditing;

            Editbutton.Text = isEditing ? "Save" : "Edit";

            if (!isEditing)
            {
                lec.FirstName = NameLecturer.Text;
                lec.LastName = NameLecturer2.Text;
                lec.Id = IdLecturer.Text;
                lec.Email = gmailLecturer.Text;
            }
        }
        //עריכת תמונה
        private void PictureNew_Click(object sender, EventArgs e)
        {
            if (!isEditingPicture)
            {
                OpenFileDialog ofd = new OpenFileDialog();
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pendingPhoto = Image.FromFile(ofd.FileName);
                    lec.Photo = pendingPhoto;
                    PictureNew.Text = "Save pic";
                    isEditingPicture = true;
                }
            }
            else
            {
                if (pendingPhoto != null)
                {
                    lec.Photo = pendingPhoto;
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

                // שליפת ת.ז באופן כללי – רק אם זה טיפוס שיש לו Id
                string id = null;
                if (p is Student s) id = s.Id;
                else if (p is TA t) id = t.Id;
                else if (p is Lecturer l) id = l.Id;
                else if (p is HeadOfDepartment h) id = h.Id;

                bool match = false;
                if (searchType == "שם")
                    match = fullName.ToLower().Contains(query);
                else if (searchType == "מספר מזהה" && !string.IsNullOrEmpty(id))
                    match = id.ToLower().Contains(query);
                else if (searchType == "סוג")
                    match = type.ToLower().Contains(query);

                if (match)
                    SearchResults.Items.Add($"{fullName} | {p.Email} | {type}");
            }

            if (SearchResults.Items.Count == 0)
                SearchResults.Items.Add("לא נמצאו תוצאות.");
        }

        //הגדרות
        private void SettingsChanged(object sender, EventArgs e)
        {
            if (darkModeCheckBox.Checked)
                this.BackColor = Color.FromArgb(30, 30, 30); // רקע כהה
            else
                this.BackColor = SystemColors.Control; // רקע רגיל
        }
        private void textSizeTrackBar_Scroll(object sender, EventArgs e)
        {

            float newSize = textSizeTrackBar.Value;

            // אם המשתמש בחר ערך קטן מ-1, נוודא שהגודל לא קטן מאחד (הגנה על קריסה)
            if (newSize < 1)
                newSize = 1;

            // יצירת גופן חדש לפי הגודל שנבחר
            Font newFont = new Font(this.Font.FontFamily, newSize);

            // 
            if (colorDialog1.Color != Color.Empty)
            {
                foreach (Control ctrl in this.Controls)
                {
                    ctrl.ForeColor = colorDialog1.Color;
                    ctrl.Font = newFont;
                }
            }
            else
            {
                foreach (Control ctrl in this.Controls)
                {
                    ctrl.Font = newFont;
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
        //מילוי רשימת הסטודנטים
        private void FillstudensList()
        {

            studentsListBox.Items.Clear();

            foreach (var student in lec.TeachingStudents)
            {
                studentsListBox.Items.Add(student);
            }
        }
        //מילוי רשימת הקורסים
        private void FillCoursesList()
        {

            coursesListBox.Items.Clear();

            foreach (var course in lec.TeachingCourses)
            {
                coursesListBox.Items.Add(course);
            }
        }

      
    }
}
        
