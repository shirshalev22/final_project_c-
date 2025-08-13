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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;


namespace finalProject
{
    public partial class HeadOfDepartmentFrom : Form
    {
        private University university = Program.Uni;

        private HeadOfDepartment head; // מופע של ראש מחלקה

        private bool isEditingFavorites = false; // מצב עריכה של מועדפים
        private bool isEditing = false; // האם במצב עריכת פרטים אישיים
        private Image pendingPhoto = null;
        private bool isEditingPicture = false;


        public HeadOfDepartmentFrom(HeadOfDepartment head)
        {
            InitializeComponent();
            ConnectEventHandlers();
            this.head = head;

        }

        private void HeadOfDepartmentFrom_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void HeadOfDepartmentForm_Load(object sender, EventArgs e)
        {

            //מילוי כל הרשימות
            FillTracksList();
            FillCoursesList();
            FillLecturersList();
            FillStudentsList();
            FillTAsList();
            FillTeachingStudentsList();
            FillTeachingCoursesList();
            LoadCoursesForLecturer();
            LoadCoursesForTA();
            LoadTracksForStudent();


            // הצגת פרטים אישיים בטופס
            NameHead.Text = head.FirstName;
            NameHead2.Text = head.LastName;
            IdHead.Text = head.Id;
            ageHead.Text = head.GetAge().ToString();
            gmailHead.Text = head.Email;
            HeadPicture.Image = head.Photo;
            txbEmpNum.Text = head.EmployeeNumber;
            txbStars.Text = head.Stars.ToString();


            // אתחול תיבת סוג חיפוש
            comboBoxSearchType.Items.AddRange(new[] { "שם", "מספר מזהה", "סוג" });
            comboBoxSearchType.SelectedIndex = 0;

            // הצגת הודעות
            List<Message> msgs = head.Messages?.Where(m => m != null).ToList() ?? new List<Message>();
            UpdateMessagesUI(msgs);
        }

        private void ConnectEventHandlers()
        {


            AddLecturerButton.Click += AddLecturerButton_Click;
            RemoveLecturerButton.Click += RemoveLecturerButton_Click;
            AddStudentButton.Click += AddStudentButton_Click;
            RemoveStudentButton.Click += RemoveStudentButton_Click;
            AddTaButton.Click += AddTAButton_Click;
            RemoveTaButton.Click += RemoveTaButton_Click;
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


        //פעולה לשליחת הודעה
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
                MessageBox.Show("שם לא תקין. ודאי שהשם מכיל גם שם פרטי וגם שם משפחה.");
                return;
            }

            string firstName = nameParts[0].Trim();
            string lastName = nameParts[1].Trim();

            string messageContent = Microsoft.VisualBasic.Interaction.InputBox(
                $"הקלידי את ההודעה שברצונך לשלוח אל {fullName}:",
                "שליחת הודעה", "");

            if (!string.IsNullOrWhiteSpace(messageContent))
            {
                Message newMessage = new Message("HeadOfDepartment", head.FirstName + " " + head.LastName, messageContent);

                bool found = false;

                if (recipientType == "Student")
                {
                    var student = Program.Uni.Students.FirstOrDefault(s => s.FirstName == firstName && s.LastName == lastName);
                    if (student != null)
                    {
                        student.Messages.Add(newMessage);
                        found = true;
                    }
                }
                else if (recipientType == "TA")
                {
                    var ta = Program.Uni.TAs.FirstOrDefault(t => t.FirstName == firstName && t.LastName == lastName);
                    if (ta != null)
                    {
                        ta.Messages.Add(newMessage);
                        found = true;
                    }
                }
                else if (recipientType == "Lecturer")
                {
                    var lec = Program.Uni.Lecturers.FirstOrDefault(l => l.FirstName == firstName && l.LastName == lastName);
                    if (lec != null)
                    {
                        lec.Messages.Add(newMessage);
                        found = true;
                    }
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
                else
                {
                    MessageBox.Show("לא נמצא משתמש תואם לשליחת ההודעה.");
                }
            }
        }

        //הוספת סטודנט
        private void AddStudentButton_Click(object sender, EventArgs e)
        {
            //לוקחים את הפרטים
            string firstName = studentFirstNameTextBox.Text.Trim();
            string lastName = studentLastNameTextBox.Text.Trim();
            string id = studentIdTextBox.Text.Trim();

            
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("נא למלא את כל השדות");
                return;
            }

            //בודקים אם קיים
            if (head.Students.Any(s => s.Id == id))
            {
                MessageBox.Show("סטודנט עם תעדות זהות זו כבר קיים");
                return;
            }

            if (cmbTrackStudent.SelectedItem != null)
            {
                string selectedTrackName = cmbTrackStudent.SelectedItem.ToString();

                if (Enum.TryParse(selectedTrackName, out TrackType track)) 
                {
                    Student s = new Student(id, firstName, lastName, track);
                    Track existingTrack = university.Tracks.FirstOrDefault(t => t.TrackType == track);
                    //הוספה לאוניברסיטה
                    existingTrack.Students.Add(s);
                    Program.Uni.Students.Add(s);
                    head.Students.Add(s);
                    Program.Uni.SaveAll();
                    studentListBox.Items.Add($"{s.FirstName} {s.LastName} - ({s.Id})");
                    MessageBox.Show("הסטודנט נוצר בהצלחה! עליו להירשם למערכת כדי להשלים את הפרטים.");
                }
                else
                {
                    MessageBox.Show("המסלול שנבחר אינו תקין");
                }
            }
            else
            {
                MessageBox.Show("יש לבחור מסלול");
            }

            //ניקוי שדות
            studentFirstNameTextBox.Clear();
            studentLastNameTextBox.Clear();
            studentIdTextBox.Clear();
            cmbTrackStudent.Items.Clear();
        }

        //הסרת סטודנט
        private void RemoveStudentButton_Click(object sender, EventArgs e)
        {
            if (studentListBox.SelectedItem != null)
            {
                //לוקחים את הפרטים
                string selectedText = studentListBox.SelectedItem.ToString();
                string id = selectedText.Split('(', ')')[1];

                var toRemove = head.Students.FirstOrDefault(s => s.Id == id);
                if (toRemove != null)
                {
                    //מסירים אותו מהאוניברסיטה 
                    head.Students.Remove(toRemove);
                    university.Students.RemoveAll(s => s.Id == id);

                    studentListBox.Items.Remove(selectedText);
                    university.SaveAll();

                    MessageBox.Show($"הסטודנט עם ID {id} הוסר בהצלחה");
                }
                else
                {
                    MessageBox.Show("הסטודנט לא נמצא ברשימה.");
                }
            }
            else
            {
                MessageBox.Show("יש לבחור סטודנט להסרה");
            }
        }


        //הוספת מרצה
        private void AddLecturerButton_Click(object sender, EventArgs e)
        {
            //לוקחים את הפרטים
            string firstName = lecturerFirstNameTextBox.Text.Trim();
            string lastName = lecturerLastNameTextBox.Text.Trim();
            string id = lecturerIdTextBox.Text.Trim();

            //בדיקות תקינות השדות
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("נא למלא את כל השדות");
                return;
            }
            if (Program.Uni.Lecturers.Any(l => l.Id == id))
            {
                MessageBox.Show("מרצה עם תעודת זהות זו כבר קיים");
                return;
            }
            if (checkedListBoxCoursesLecturer.CheckedItems.Count == 0)
            {
                MessageBox.Show("יש לבחור לפחות קורס אחד שהמרצה ילמד");
                return;
            }

            //לוקחים את המסלול של הקורס הראשון(רוצים לדעת האם כולם מאותו מסלול(
            Course firstCourse = (Course)checkedListBoxCoursesLecturer.CheckedItems[0];
            TrackType commonTrack = firstCourse.TrackType;

            // בדיקה שכולם מאותו מסלול
            foreach (Course selected in checkedListBoxCoursesLecturer.CheckedItems)
            {
                if (selected.TrackType != commonTrack)
                {
                    MessageBox.Show("כל הקורסים צריכים להיות מאותו מסלול!");
                    return;
                }
            }


            
            Lecturer l = new Lecturer(id, firstName, lastName, head.Expertise);


            // הוספת הקורסים
            foreach (Course selected in checkedListBoxCoursesLecturer.CheckedItems)
            {
                l.TeachingCourses.Add(selected);
            }


            // הוספה לאוניברסיטה
            Program.Uni.Lecturers.Add(l);
            head.Lecturers.Add(l);
            Program.Uni.SaveAll();
            lecturerListBox.Items.Add($"{l.FirstName} {l.LastName} - ({l.Id})");
            MessageBox.Show("המרצה נוצר בהצלחה! עליו להירשם למערכת כדי להשלים את הפרטים.");

            // ניקוי שדות
            lecturerFirstNameTextBox.Clear();
            lecturerLastNameTextBox.Clear();
            lecturerIdTextBox.Clear();
            foreach (int i in checkedListBoxCoursesLecturer.CheckedIndices)
                checkedListBoxCoursesLecturer.SetItemChecked(i, false);
        }


        //הסרת מרצה
        private void RemoveLecturerButton_Click(object sender, EventArgs e)
        {
            if (lecturerListBox.SelectedItem != null)
            {
                //לוקחים את הפרטים
                string selectedText = lecturerListBox.SelectedItem.ToString();
                string id = selectedText.Split('(', ')')[1];

                var toRemove = head.Lecturers.FirstOrDefault(l => l.Id == id);
                if (toRemove != null)
                {
                    //מסירים מהאוניברסיטה
                    head.Lecturers.Remove(toRemove);
                    university.Lecturers.RemoveAll(l => l.Id == id);

                    lecturerListBox.Items.Remove(selectedText);
                    university.SaveAll();

                    MessageBox.Show($"{id} :ID-הוסר בהצלחה המרצה עם ה");
                }
                else
                {
                    MessageBox.Show("המרצה לא נמצא ברשימה");
                }
            }
            else
            {
                MessageBox.Show("יש לבחור מרצה להסרה");
            }
        }





        //הוספת מתרגל
        private void AddTAButton_Click(object sender, EventArgs e)
        {
            //לוחקים את הפרטים
            string firstName = taFirstNameTextBox.Text.Trim();
            string lastName = taLastNameTextBox.Text.Trim();
            string id = taIdTextBox.Text.Trim();

            // בדיקות תקינות השדות
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("נא למלא את כל השדות");
                return;
            }
            if (Program.Uni.TAs.Any(t => t.Id == id))
            {
                MessageBox.Show("מתרגל עם תעודת זהות זו כבר קיים");
                return;
            }
            if (checkedListCoursesTA.CheckedItems.Count == 0)
            {
                MessageBox.Show("יש לבחור לפחות קורס אחד שהמתרגל יתרגל");
                return;
            }

            
            Course firstCourse = (Course)checkedListCoursesTA.CheckedItems[0];
            TrackType commonTrack = firstCourse.TrackType;

            // ווידוא שכל הקורסים הם מאותו מסלול
            foreach (Course selected in checkedListCoursesTA.CheckedItems)
            {
                if (selected.TrackType != commonTrack)
                {
                    MessageBox.Show("כל הקורסים צריכים להיות מאותו מסלול!");
                    return;
                }
            }

            
            TA ta = new TA(id, firstName, lastName, commonTrack);

            // הוספת הקורסים לרשימות
            foreach (Course selected in checkedListCoursesTA.CheckedItems)
            {
                ta.TeachingCourses.Add(selected);         
            }

            // הוספה למסלול
            Track existingTrack = Program.Uni.Tracks.FirstOrDefault(t => t.TrackType == commonTrack);
            if (existingTrack != null)
            {
                existingTrack.TAs.Add(ta);                
            }
            // הוספה למערכות כלליות ושמירה
            Program.Uni.TAs.Add(ta);                      
            head.TAs.Add(ta);
            Program.Uni.SaveAll();
            taListBox.Items.Add($"{ta.FirstName} {ta.LastName} - ({ta.Id})");
            MessageBox.Show("המתרגל נוצר בהצלחה! עליו להירשם למערכת כדי להשלים את הפרטים.");

            // ניקוי שדות
            taFirstNameTextBox.Clear();
            taLastNameTextBox.Clear();
            taIdTextBox.Clear();
            foreach (int i in checkedListCoursesTA.CheckedIndices)
                checkedListCoursesTA.SetItemChecked(i, false);
        }




        //הסרת מתרגל
        private void RemoveTaButton_Click(object sender, EventArgs e)
        {
            if (taListBox.SelectedItem != null)
            {
                //לוקחים את הפרטים
                string selectedText = taListBox.SelectedItem.ToString();
                string id = selectedText.Split('(', ')')[1];

                var toRemove = head.TAs.FirstOrDefault(t => t.Id == id);
                if (toRemove != null)
                {
                    //מסירים מהמערכת
                    head.TAs.Remove(toRemove);
                    university.TAs.RemoveAll(t => t.Id == id);

                    taListBox.Items.Remove(selectedText);
                    university.SaveAll();

                    MessageBox.Show($"המתרגל עם ID {id} הוסר בהצלחה");
                }
                else
                {
                    MessageBox.Show("המתרגל לא נמצא ברשימה.");
                }
            }
            else
            {
                MessageBox.Show("יש לבחור מתרגל להסרה");
            }
        }






        //הצגת רשימת הודעות
        private void UpdateMessagesUI(List<Message> messages)
        {
            messages = messages?.Where(m => m != null).ToList() ?? new List<Message>();
            head.Messages = messages;

            MessageStar.Items.Clear();
            foreach (var msg in messages.Where(m => m.IsFavorite))
            {
                MessageStar.Items.Add("* " + msg.ToString());
            }

            MessageRegular.Items.Clear();
            foreach (var msg in messages.Where(m => m != null))
            {
                string displayText = msg.IsFavorite ? "* " + msg.ToString() : msg.ToString();
                MessageRegular.Items.Add(displayText);
            }

            FavoriteSelector.Items.Clear();
            foreach (var msg in messages.Where(m => m != null))
            {
                FavoriteSelector.Items.Add(msg.Content, msg.IsFavorite);
            }

            FavoriteSelector.Visible = isEditingFavorites;
            EditFavoritesButton.Visible = true;
        }



        //עריכת הודעות מועדפות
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

                    var msg = head.Messages.FirstOrDefault(m => m.Content == content);
                    if (msg != null)
                        msg.IsFavorite = isChecked;
                }
            }

            UpdateMessagesUI(head.Messages);
        }

        //סידור ההודעות לפי תאריך
        private void SortByDateButton_Click(object sender, EventArgs e)
        {
            var sorted = head.Messages.OrderByDescending(m => m.Date).ToList();
            UpdateMessagesUI(sorted);
        }

        // סידור ההודעות לפני מועדפים
        private void SortByFavoriteButton_Click(object sender, EventArgs e)
        {
            var sorted = head.Messages.OrderByDescending(m => m.IsFavorite).ThenByDescending(m => m.Date).ToList();
            UpdateMessagesUI(sorted);
        }

        //סידור ההודעות לפי סוג
        private void SortBySenderTypeButton_Click(object sender, EventArgs e)
        {
            List<string> priority = new List<string> { "HeadOfDepartment", "Lecturer", "TA", "Student" };
            var sorted = head.Messages.OrderBy(m => priority.IndexOf(m.SenderType)).ThenByDescending(m => m.Date).ToList();
            UpdateMessagesUI(sorted);
        }

        //כפתור עריכה
        private void Editbutton_Click(object sender, EventArgs e)
        {
            isEditing = !isEditing;

            NameHead.ReadOnly = !isEditing;
            NameHead2.ReadOnly = !isEditing;
            IdHead.ReadOnly = !isEditing;
            gmailHead.ReadOnly = !isEditing;

            Editbutton.Text = isEditing ? "Save" : "Edit";

            if (!isEditing)
            {
                head.FirstName = NameHead.Text;
                head.LastName = NameHead2.Text;
                head.Id = IdHead.Text;
                head.Email = gmailHead.Text;
            }
        }

        //כפתור עריכת תמונה
        private void PictureNew_Click(object sender, EventArgs e)
        {
            if (!isEditingPicture)
            {
                OpenFileDialog ofd = new OpenFileDialog();
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pendingPhoto = Image.FromFile(ofd.FileName);
                    head.Photo = pendingPhoto;
                    PictureNew.Text = "Save pic";
                    isEditingPicture = true;
                }
            }
            else
            {
                if (pendingPhoto != null)
                {
                    head.Photo = pendingPhoto;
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
            // קבלת הגודל החדש של הטקסט מתוך הסליידר
            float newSize = textSizeTrackBar.Value;


            if (newSize < 1)
                newSize = 1;


            Font newFont = new Font(this.Font.FontFamily, newSize);


            if (colorDialog1.Color != Color.Empty)
            {
                foreach (Control ctrl in this.Controls)
                {
                    ctrl.ForeColor = colorDialog1.Color; // עדכון צבע הטקסט
                    ctrl.Font = newFont; // עדכון גודל הטקסט
                }
            }
            else
            {
                foreach (Control ctrl in this.Controls)
                {
                    ctrl.Font = newFont; // עדכון גודל הטקסט בלבד
                }
            }
        }


        //כפתור בחירת צבע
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

        //מילוי רשימת הסטודנטים בהתמחות
        private void FillStudentsList()
        {
            studentListBox.Items.Clear();

            foreach (var s in head.Students)
            {
                studentListBox.Items.Add($"{s.FirstName} {s.LastName} - ({s.Id})");
            }
        }
        //מילוי רשימת הסטודנטים שהראש מחלקה מלמד
        private void FillTeachingStudentsList()
        {
            listBoxTeachingStudents.Items.Clear();

            foreach (var s in head.TeachingStudents)
            {
                listBoxTeachingStudents.Items.Add($"{s.FirstName} {s.LastName} - ({s.Id})");
            }
        }
        // מילוי רשימת הקורסים שהראש מחלקה מלמד
        private void FillTeachingCoursesList()
        {
            listBoxTeachingCourses.Items.Clear();

            foreach (var c in head.TeachingCourses)
            {
                listBoxTeachingCourses.Items.Add(c.Name);
            }
        }
        //מילוי רשימת המרצים בהתמחות
        private void FillLecturersList()
        {
            lecturerListBox.Items.Clear();

            foreach (var l in head.Lecturers)
            {
                lecturerListBox.Items.Add($"{l.FirstName} {l.LastName} - ({l.Id})");
            }
        }
        //מילוי רשימת המתרגלים
        private void FillTAsList()
        {
            taListBox.Items.Clear();

            foreach (var ta in head.TAs)
            {
                taListBox.Items.Add($"{ta.FirstName} {ta.LastName} - ({ta.Id})");
            }
        }
        //מילוי רשימת המסלולים
        private void FillTracksList()
        {

            trackListBox.Items.Clear();

            foreach (var track in head.Tracks)
            {
                trackListBox.Items.Add(track.TrackType.ToString());
            }
        }
        //מילוי רשימת הקורסים
        private void FillCoursesList()
        {

            courseListBox.Items.Clear();

            foreach (var course in head.ExpertiseCourses)
            {
                courseListBox.Items.Add(course);
            }
        }
        //מילוי הקורסים למרצה שכמוסיפים מרצה חדש
        private void LoadCoursesForLecturer()
        {
            checkedListBoxCoursesLecturer.Items.Clear();
            foreach (var course in head.ExpertiseCourses)
            {
                checkedListBoxCoursesLecturer.Items.Add(course);
            }
        }
        //מילוי הקורסים למתרגל כשמוסיפים מתרגל חדש
        private void LoadCoursesForTA()
        {
            checkedListCoursesTA.Items.Clear();
            foreach (var course in head.ExpertiseCourses)
            {
                checkedListCoursesTA.Items.Add(course);
            }
        }
        //מילוי המסלולים לסטודנט כשמוסיפים סטודנט חדש
        private void LoadTracksForStudent()
        {
            cmbTrackStudent.Items.Clear();
            foreach (var track in head.Tracks)
            {
                cmbTrackStudent.Items.Add(track.TrackType.ToString());
            }
        }

    }
}