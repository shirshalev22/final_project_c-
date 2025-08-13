using Microsoft.VisualBasic;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;


namespace finalProject
{
    public partial class TAForm : Form
    {
        private University university = Program.Uni;


        private TA ta; // מופע של ראש מתרגל


        private bool isEditingFavorites = false; // מצב עריכה של מועדפים
        private bool isEditing = false; // האם במצב עריכת פרטים אישיים
        private Image pendingPhoto = null;
        private bool isEditingPicture = false;



        public TAForm(TA ta)
        {
            InitializeComponent();
            ConnectEventHandlers();
            this.ta = ta;

        }

        private void TAForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void TAForm_Load(object sender, EventArgs e)
        {
            //מילוי כל הרשימות
            FillTeachingCoursesList();
            FillTeachingStudensList();
            FillCoursesList();

            // הצגת פרטים אישיים בטופס
            NameTA.Text = ta.FirstName;
            lastNameTA.Text = ta.LastName;
            IdTA.Text = ta.Id;
            ageTA.Text = ta.GetAge().ToString();
            emailTA.Text = ta.Email;
            TAPicture.Image = ta.Photo;
            employeeNum.Text = ta.StudentNumber;





            // אתחול תיבת סוג חיפוש
            comboBoxSearchType.Items.AddRange(new[] { "שם", "מספר מזהה", "סוג" });
            comboBoxSearchType.SelectedIndex = 0;

            // הצגת הודעות
            ta.Messages = ta.Messages.ToList();
            UpdateMessagesUI(ta.Messages);


        }

        private void ConnectEventHandlers()
        {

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
        //שליחת הודעה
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

            MessageBox.Show($"{fullName}: {recipientType}");

            string[] nameParts = fullName.Split(' ');
            if (nameParts.Length < 2)
            {
                MessageBox.Show("שם לא תקין.");
                return;
            }

            string firstName = nameParts[0].Trim();
            string lastName = nameParts[1].Trim();

            string messageContent = Microsoft.VisualBasic.Interaction.InputBox(
                $"כתוב/כתבי הודעה ל-{fullName}:",
                "שליחת הודעה", "");

            if (!string.IsNullOrWhiteSpace(messageContent))
            {
                Message newMessage = new Message("TA", ta.FirstName + " " + ta.LastName, messageContent);

                bool found = false;

                if (recipientType == "Student")
                {
                    MessageBox.Show("הוא סטודנט");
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

        //------------ הצגת הודעות ----------------


        private void UpdateMessagesUI(List<Message> messages)
        {
            ta.Messages = messages;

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

                    var msg = ta.Messages.FirstOrDefault(m => m.Content == content);
                    if (msg != null)
                        msg.IsFavorite = isChecked;
                }
            }

            UpdateMessagesUI(ta.Messages);
        }
        private void SortByDateButton_Click(object sender, EventArgs e)
        {
            var sorted = ta.Messages.OrderByDescending(m => m.Date).ToList();
            UpdateMessagesUI(sorted);
        }
        private void SortByFavoriteButton_Click(object sender, EventArgs e)
        {
            var sorted = ta.Messages.OrderByDescending(m => m.IsFavorite).ThenByDescending(m => m.Date).ToList();
            UpdateMessagesUI(sorted);
        }
        private void SortBySenderTypeButton_Click(object sender, EventArgs e)
        {
            List<string> priority = new List<string> { "HeadOfDepartment", "Lecturer", "TA", "Student" };
            var sorted = ta.Messages.OrderBy(m => priority.IndexOf(m.SenderType)).ThenByDescending(m => m.Date).ToList();
            UpdateMessagesUI(sorted);
        }

        //עריכה
        private void Editbutton_Click(object sender, EventArgs e)
        {
            isEditing = !isEditing;

            NameTA.ReadOnly = !isEditing;
            lastNameTA.ReadOnly = !isEditing;
            IdTA.ReadOnly = !isEditing;
            emailTA.ReadOnly = !isEditing;

            Editbutton.Text = isEditing ? "Save" : "Edit";

            if (!isEditing)
            {
                ta.FirstName = NameTA.Text;
                ta.LastName = lastNameTA.Text;
                ta.Id = IdTA.Text;
                ta.Email = emailTA.Text;
            }
        }
        //בחירת תמונה חדשה
        private void PictureNew_Click(object sender, EventArgs e)
        {
            if (!isEditingPicture)
            {
                OpenFileDialog ofd = new OpenFileDialog();
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pendingPhoto = Image.FromFile(ofd.FileName);
                    ta.Photo = pendingPhoto;
                    PictureNew.Text = "Save pic";
                    isEditingPicture = true;
                }
            }
            else
            {
                if (pendingPhoto != null)
                {
                    ta.Photo = pendingPhoto;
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


            if (newSize < 1)
                newSize = 1;

            // יצירת גופן חדש לפי הגודל שנבחר
            Font newFont = new Font(this.Font.FontFamily, newSize);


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
        //מילוי רשימת הסטודנטים שהוא מלמד
        private void FillTeachingStudensList()
        {

            teachingStudentsListBox.Items.Clear();

            foreach (var student in ta.TeachingStudents)
            {
                teachingStudentsListBox.Items.Add(student);
            }
        }
        //מילוי רשימת הקורסים שהוא מלמד
        private void FillTeachingCoursesList()
        {

            teachingCoursesListBox.Items.Clear();

            foreach (var course in ta.TeachingCourses)
            {
                coursesListBox.Items.Add(course);
            }
        }
        //מילוי רשימת הקורסים שהוא לומד
        private void FillCoursesList()
        {
            coursesListBox.Items.Clear();

            foreach (var course in ta.Courses)
            {
                coursesListBox.Items.Add(course);
            }
        }

        
    }
}
