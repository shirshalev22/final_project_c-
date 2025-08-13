using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace finalProject
{
    public partial class logAndRegForm : Form
    {
        //גישה לאובייקט המרכזי של האוניברסיטה
        private University university = Program.Uni;

        public logAndRegForm()
        {
            InitializeComponent();
            cmbTrackStudent.Items.AddRange(Enum.GetNames(typeof(TrackType)));
            cmbTrackTA.Items.AddRange(Enum.GetNames(typeof(TrackType)));
            cmbExpertiseLecturer.Items.AddRange(Enum.GetNames(typeof(ExpertiseType)));
            cmbExpertiseHead.Items.AddRange(Enum.GetNames(typeof(ExpertiseType)));
            pnlLogin.Visible = true;
            pnlReg.Visible = false;
            pnlReg.Size = new Size(this.Width, this.Height);
            pnlReg.Location = new Point(0, 0);
            pnlLogin.Size = new Size(this.Width, this.Height);
            pnlLogin.Location = new Point(0, 0);
            checkedListCoursesHead.Size = new Size(this.Width, this.Height);
            checkedListCoursesHead.Location = new Point(0, 0);
        }

            // בדיקת תקינות טלפון
            private bool IsValidPhone(string phone)
            {
                return phone.Length == 10 && phone.StartsWith("05") && phone.All(char.IsDigit);
            }

            // בדיקת תקינות סיסמה
            private bool IsValidPassword(string password)
            {
                return password.Length >= 6 &&
                   password.Any(char.IsUpper) &&
                   password.Any(char.IsLower) &&
                   password.Any(char.IsDigit);
            }

            // בדיקת תקינות מייל
            private bool IsValidEmail(string email)
            {
                return email.Contains("@") && email.Contains(".");
            }


        Random rnd = new Random();


        private void LogAndRegForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }


        // ============================ Picture ============================

        private string selectedImagePathStudent = "";
        private string selectedImagePathTA = "";
        private string selectedImagePathLecturer = "";
        private string selectedImagePathHead = "";

        private void ChooseImage(PictureBox pic, ref string selectedPath)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedPath = ofd.FileName;
                pic.Image = Image.FromFile(selectedPath);
                pic.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        // הפעלת הכפתורים לבחירת תמונה
        private void btnChooseImageStudent_Click(object sender, EventArgs e) => ChooseImage(picStudent, ref selectedImagePathStudent);
        private void btnChooseImageTA_Click(object sender, EventArgs e) => ChooseImage(picTA, ref selectedImagePathTA);
        private void btnChooseImageLecturer_Click(object sender, EventArgs e) => ChooseImage(picLecturer, ref selectedImagePathLecturer);
        private void btnChooseImageHead_Click(object sender, EventArgs e) => ChooseImage(picHead, ref selectedImagePathHead);


        // ============================  Back To Login ============================

        private void linkBackFromStudent_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pnlReg.Visible = false;
            pnlLogin.Visible = true;
        }
        private void linkBackFromTA_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pnlReg.Visible = false;
            pnlLogin.Visible = true;
        }
        private void linkBackFromLecturer_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pnlReg.Visible = false;
            pnlLogin.Visible = true;
        }
        private void linkBackFromHead_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pnlReg.Visible = false;
            pnlLogin.Visible = true;
        }

        private void linkGoReg_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pnlLogin.Visible = false;
            pnlReg.Visible = true;
        }


        // ============================ Student ============================

        //כפתור הרשמה
        private void btnSignUpStudent_Click(object sender, EventArgs e)
        {
            //קריאה מהשדות בטופס
            string id = txbIdStudent.Text.Trim();
            string fname = txbFNameStudent.Text.Trim();
            string lname = txbLNameStudent.Text.Trim();
            string phone = txbPhoneStudent.Text.Trim();
            string email = txbEmailStudent.Text.Trim();
            string username = txbUserStudent.Text.Trim();
            string password = txbPassStudent.Text.Trim();
            DateTime birthDate = dtpBirthStudent.Value;
            string trackStr = cmbTrackStudent.SelectedItem?.ToString();

            //בדיקות תקינות השדות
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(fname) || string.IsNullOrWhiteSpace(lname) ||
                string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(trackStr) || string.IsNullOrWhiteSpace(selectedImagePathStudent))
            {
                MessageBox.Show("יש למלא את כל השדות כולל מסלול ותמונה.");
                return;
            }
            if (!IsValidPhone(phone))
            {
                MessageBox.Show("מספר טלפון לא תקין. יש להזין מספר בן 10 ספרות שמתחיל ב-05.");
                return;
            }
            if (!IsValidEmail(email))
            {
                MessageBox.Show("כתובת מייל לא תקינה.");
                return;
            }
            if (!IsValidPassword(password))
            {
                MessageBox.Show("הסיסמה חייבת להכיל לפחות 6 תווים, אות גדולה, אות קטנה ומספר.");
                return;
            }
            string userFile = "../../../users.txt";
            if (File.ReadAllLines(userFile).Any(line => line.StartsWith(username + ",")))
            {
                MessageBox.Show("שם המשתמש כבר קיים.");
                return;
            }

            //בודקים האם הראש מחלקה הוסיף אותו למערכת
            var existing = Program.Uni.Students.FirstOrDefault(s => s.Id == id);
            if (existing == null)
            {
                MessageBox.Show("תעודת זהות לא קיימת במערכת. פנה לראש המחלקה");
                return;
            }

            string imageFolder = @"C:\\university_files\\pictures";
            Directory.CreateDirectory(imageFolder);
            string imageFileName = id + Path.GetExtension(selectedImagePathStudent);
            string fullImagePath = Path.Combine(imageFolder, imageFileName);
            File.Copy(selectedImagePathStudent, fullImagePath, true);

            TrackType trackType = (TrackType)Enum.Parse(typeof(TrackType), trackStr);
            Track existingTrack = university.Tracks.FirstOrDefault(t => t.TrackType == trackType);
            if (existingTrack == null)
            {
                existingTrack = new Track(trackType);
                university.Tracks.Add(existingTrack);
            }
            //השלמת פרטים לאובייקט שהראש מחלקה יצר
            existing.FirstName = fname;
            existing.LastName = lname;
            existing.Phone = phone;
            existing.Email = email;
            existing.BirthDate = birthDate;
            existing.ImageFileName = imageFileName;
            existing.Photo = Image.FromFile(fullImagePath);
            existing.Track = trackType;

            //הוספת הקורסים
            existing.Courses = existingTrack.Courses
                .Select(c =>
                {
                    var realCourse = university.Courses.FirstOrDefault(u => u.Name == c.Name);
                    if (realCourse == null)
                    {
                        university.Courses.Add(c);
                        return c;
                    }
                    return realCourse;
                })
                .ToList();

            existing.CurrentCredits = existing.Courses.Sum(c => c.Credits);
            existing.TotalCredits = 120;

            // שיוך למרצים, מתרגלים וראשי מחלקה שמלמדים את הקורסים שלו
            foreach (var course in existing.Courses)
            {
                foreach (var lecturer in university.Lecturers.Where(l => l.TeachingCourses.Any(c => c.Name == course.Name)))
                {
                    if (!lecturer.TeachingStudents.Any(s => s.Id == existing.Id))
                        lecturer.TeachingStudents.Add(existing);
                }

                foreach (var ta in university.TAs.Where(t => t.TeachingCourses.Any(c => c.Name == course.Name)))
                {
                    if (!ta.TeachingStudents.Any(s => s.Id == existing.Id))
                        ta.TeachingStudents.Add(existing);
                }

                foreach (var head in university.Heads.Where(h => h.TeachingCourses.Any(c => c.Name == course.Name)))
                {
                    if (!head.TeachingStudents.Any(s => s.Id == existing.Id))
                        head.TeachingStudents.Add(existing);
                }
            }

            //הוספה למסלול המתאים
            if (!existingTrack.Students.Any(s => s.Id == existing.Id))
                existingTrack.Students.Add(existing);
            //הוספה לקורסים המתאימים
            foreach (var course in existing.Courses)
            {
                if (!course.StudentList.Any(s => s.Id == existing.Id))
                    course.StudentList.Add(existing);
            }

            //הוספה למערכת ושמירה
            if (!university.Students.Any(s => s.Id == existing.Id))
                university.Students.Add(existing);
            if (!university.AllUsers.Any(u => u.Id == existing.Id))
                university.AllUsers.Add(existing);
            university.SaveAll();
            File.AppendAllText(userFile, $"{username},{password},{id},Student{Environment.NewLine}");

            MessageBox.Show("נרשמת בהצלחה כסטודנט!");
            // חזרה אחורה
            linkBackFromStudent_LinkClicked(null, null);
        }




        // ============================ TA ============================
        //מילוי הרשימות
        private void cmbTrackTA_SelectedIndexChanged(object sender, EventArgs e)
        {
            checkedListCoursesTA.Items.Clear();

            if (cmbTrackTA.SelectedItem != null)
            {
                TrackType track = (TrackType)Enum.Parse(typeof(TrackType), cmbTrackTA.SelectedItem.ToString());

                if (Catalogs.TrackCatalog.DefaultCourses.ContainsKey(track))
                {
                    foreach (var course in Catalogs.TrackCatalog.DefaultCourses[track])
                        checkedListCoursesTA.Items.Add(course);
                }
            }
        }

        //כפתור הרשמה
        private void btnSignUpTA_Click(object sender, EventArgs e)
        {
            //קריאה מהשדות בטופס
            string id = txbIdTA.Text.Trim();
            string fname = txbFNameTA.Text.Trim();
            string lname = txbLNameTA.Text.Trim();
            string phone = txbPhoneTA.Text.Trim();
            string email = txbEmailTA.Text.Trim();
            string username = txbUserTA.Text.Trim();
            string password = txbPassTA.Text.Trim();
            DateTime birthDate = dtpBirthTA.Value;
            string trackStr = cmbTrackTA.SelectedItem?.ToString();

            //בדיקת תקינות
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(fname) || string.IsNullOrWhiteSpace(lname) ||
                string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(trackStr) || string.IsNullOrWhiteSpace(selectedImagePathTA))
            {
                MessageBox.Show("יש למלא את כל השדות כולל תמונה ומסלול.");
                return;
            }
            if (!IsValidPhone(phone))
            {
                MessageBox.Show("מספר טלפון לא תקין. יש להזין מספר בן 10 ספרות שמתחיל ב-05.");
                return;
            }
            if (!IsValidEmail(email))
            {
                MessageBox.Show("כתובת מייל לא תקינה.");
                return;
            }
            if (!IsValidPassword(password))
            {
                MessageBox.Show("הסיסמה חייבת להכיל לפחות 6 תווים, אות גדולה, אות קטנה ומספר.");
                return;
            }
            string userFile = "../../../users.txt";
            if (File.ReadAllLines(userFile).Any(line => line.StartsWith(username + ",")))
            {
                MessageBox.Show("שם המשתמש כבר קיים.");
                return;
            }
            //בודקים האם הראש מחלקה הוסיף אותו למערכת
            var existing = Program.Uni.TAs.FirstOrDefault(t => t.Id == id);
            if (existing == null)
            {
                MessageBox.Show("תעודת זהות לא קיימת במערכת. פנה לראש המחלקה");
                return;
            }

            string imageFolder = @"C:\\university_files\\pictures";
            Directory.CreateDirectory(imageFolder);
            string imageFileName = id + Path.GetExtension(selectedImagePathTA);
            string fullImagePath = Path.Combine(imageFolder, imageFileName);
            File.Copy(selectedImagePathTA, fullImagePath, true);

            TrackType track = (TrackType)Enum.Parse(typeof(TrackType), trackStr);
            Track existingTrack = university.Tracks.FirstOrDefault(t => t.TrackType == track);
            if (existingTrack == null)
            {
                existingTrack = new Track(track);
                university.Tracks.Add(existingTrack);
            }

            var courseObjs = Catalogs.TrackCatalog.DefaultCourses[track];
            //השלמת הפרטים לאובייקט שהראש מחלקה יצר
            existing.FirstName = fname;
            existing.LastName = lname;
            existing.Phone = phone;
            existing.Email = email;
            existing.BirthDate = birthDate;
            existing.ImageFileName = imageFileName;
            existing.Photo = Image.FromFile(fullImagePath);
            existing.Track = track;
            existing.TotalCredits = 120;
            existing.CurrentCredits = courseObjs.Count * 3;

            
            if (!existingTrack.TAs.Any(t => t.Id == existing.Id))
                existingTrack.TAs.Add(existing);
            //הוספת הקורסים
            existing.Courses = existingTrack.Courses
                .Select(c =>
                {
                    var realCourse = university.Courses.FirstOrDefault(u => u.Name == c.Name);
                    if (realCourse == null)
                    {
                        university.Courses.Add(c);
                        return c;
                    }
                    return realCourse;
                })
                .ToList();
            //הוספת הקורסים שהוא מלמד
            foreach (Course selected in checkedListCoursesTA.CheckedItems)
            {
                if (!existing.TeachingCourses.Any(c => c.Name == selected.Name))
                    existing.TeachingCourses.Add(selected);
            }
            //הוספה לקורסים המתאימים
            foreach (var course in existing.Courses)
            {
                if (!course.StudentList.Any(p => p.Id == existing.Id))
                    course.StudentList.Add(existing);
            }

            //הוספה למערכת ושמירה
            if (!university.TAs.Any(t => t.Id == existing.Id))
                university.TAs.Add(existing);
            if (!university.AllUsers.Any(u => u.Id == existing.Id))
                university.AllUsers.Add(existing);

            university.SaveAll();
            File.AppendAllText(userFile, $"{username},{password},{id},TA{Environment.NewLine}");

            MessageBox.Show("נרשמת כמתרגל בהצלחה!");
            // חזרה אחורה
            linkBackFromTA_LinkClicked(null, null);
        }


        // ============================ Lecturer ============================
        //כפתור הרשמה
        private void btnSignUpLecturer_Click(object sender, EventArgs e)
        {
            //קריאה מהשדות בטופס
            string id = txbIdLecturer.Text.Trim();
            string fname = txbFNameLecturer.Text.Trim();
            string lname = txbLNameLecturer.Text.Trim();
            string phone = txbPhoneLecturer.Text.Trim();
            string email = txbEmailLecturer.Text.Trim();
            string username = txbUserLecturer.Text.Trim();
            string password = txbPassLecturer.Text.Trim();
            string expertise = cmbExpertiseLecturer.SelectedItem?.ToString();
            DateTime birthDate = dtpBirthLecturer.Value;

            // בדיקות תקינות
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(fname) || string.IsNullOrWhiteSpace(lname) ||
                string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(expertise) || string.IsNullOrWhiteSpace(selectedImagePathLecturer))
            {
                MessageBox.Show("יש למלא את כל השדות כולל התמחות ותמונה.");
                return;
            }

            if (!IsValidPhone(phone))
            {
                MessageBox.Show("מספר טלפון לא תקין. יש להזין מספר בן 10 ספרות שמתחיל ב-05.");
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("כתובת מייל לא תקינה.");
                return;
            }

            if (!IsValidPassword(password))
            {
                MessageBox.Show("הסיסמה חייבת להכיל לפחות 6 תווים, אות גדולה, אות קטנה ומספר.");
                return;
            }

            string userFile = "../../../users.txt";
            if (File.ReadAllLines(userFile).Any(line => line.StartsWith(username + ",")))
            {
                MessageBox.Show("שם המשתמש כבר קיים.");
                return;
            }
            //בודקים האם הראש מחלקה הוסיף אותו למערכת
            var existing = Program.Uni.Lecturers.FirstOrDefault(l => l.Id == id);
            if (existing == null)
            {
                MessageBox.Show("תעודת זהות לא קיימת במערכת. פנה לראש המחלקה");
                return;
            }

            string imageFolder = @"C:\\university_files\\pictures";
            Directory.CreateDirectory(imageFolder);
            string imageFileName = id + Path.GetExtension(selectedImagePathLecturer);
            string fullImagePath = Path.Combine(imageFolder, imageFileName);
            File.Copy(selectedImagePathLecturer, fullImagePath, true);

            ExpertiseType expType = (ExpertiseType)Enum.Parse(typeof(ExpertiseType), expertise);
            //השלמת הפרטים לאובייקט שהראש מחלקה יצר
            existing.FirstName = fname;
            existing.LastName = lname;
            existing.Phone = phone;
            existing.Email = email;
            existing.BirthDate = birthDate;
            existing.ImageFileName = imageFileName;
            existing.Photo = Image.FromFile(fullImagePath);
            existing.Expertise = expType;
            existing.Stars = rnd.Next(1, 6);

            //מוסיפים את הקורסים שהוא מלמד
            foreach (string selected in checkedListCoursesLecturer.CheckedItems)
            {
                if (!existing.TeachingCourses.Any(c => c.Name == selected))
                    existing.TeachingCourses.Add(new Course { Name = selected });
            }
            //הוספה לרשימה של הראש מחלקה
            foreach (var head in university.Heads)
            {
                if (head.Expertise == expType && !head.Lecturers.Any(l => l.Id == existing.Id))
                    head.Lecturers.Add(existing);
            }

            //הוספה למערכת ושמירה
            if (!university.Lecturers.Any(l => l.Id == existing.Id))
                university.Lecturers.Add(existing);
            if (!university.AllUsers.Any(u => u.Id == existing.Id))
                university.AllUsers.Add(existing);

            university.SaveAll();
            File.AppendAllText(userFile, $"{username},{password},{id},Lecturer{Environment.NewLine}");

            MessageBox.Show("נרשמת כמרצה בהצלחה!");
            // חזרה אחורה
            linkBackFromLecturer_LinkClicked(null, null);
        }


        //מילוי הרשימות
        private void cmbExpertiseLecturer_SelectedIndexChanged(object sender, EventArgs e)
        {
            checkedListCoursesLecturer.Items.Clear();

            if (cmbExpertiseLecturer.SelectedItem != null)
            {
                ExpertiseType expertise = (ExpertiseType)Enum.Parse(typeof(ExpertiseType), cmbExpertiseLecturer.SelectedItem.ToString());

                var tracks = Catalogs.ExpertiseCatalog.ExpertiseToTracks[expertise];
                var allCourses = new HashSet<string>();

                foreach (var track in tracks)
                {
                    if (Catalogs.TrackCatalog.DefaultCourses.ContainsKey(track))
                    {
                        foreach (var course in Catalogs.TrackCatalog.DefaultCourses[track])
                            allCourses.Add(course.Name);
                    }
                }

                foreach (var course in allCourses)
                    checkedListCoursesLecturer.Items.Add(course);
            }
        }


        // ============================ Head ============================

        //כפתור הרשמה
        private void btnSignUpHead_Click(object sender, EventArgs e)
        {
            // קריאה מהשדות בטופס
            string id = txbIdHead.Text.Trim();
            string fname = txbFNameHead.Text.Trim();
            string lname = txbLNameHead.Text.Trim();
            string phone = txbPhoneHead.Text.Trim();
            string email = txbEmailHead.Text.Trim();
            string username = txbUserHead.Text.Trim();
            string password = txbPassHead.Text.Trim();
            DateTime birthDate = dtpBirthHead.Value;
            string expertise = cmbExpertiseHead.SelectedItem?.ToString()?.Trim();

            //בדיקות תקינות
            if (string.IsNullOrEmpty(expertise))
            {
                MessageBox.Show("בחר התמחות לפני ההרשמה");
                return;
            }

            
            if (!Enum.TryParse(expertise, out ExpertiseType expertiseStr))
            {
                MessageBox.Show("התמחות לא תקינה: " + expertise);
                return;
            }

            
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(fname) ||
                string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(expertise) || string.IsNullOrWhiteSpace(selectedImagePathHead))
            {
                MessageBox.Show("יש למלא את כל השדות כולל תמונה.");
                return;
            }

            if (!IsValidPhone(phone))
            {
                MessageBox.Show("מספר טלפון לא תקין. יש להזין מספר בן 10 ספרות שמתחיל ב-05.");
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("כתובת מייל לא תקינה.");
                return;
            }

            if (!IsValidPassword(password))
            {
                MessageBox.Show("הסיסמה חייבת להכיל לפחות 6 תווים, אות גדולה, אות קטנה ומספר.");
                return;
            }

            string userFile = "../../../users.txt";
            if (File.ReadAllLines(userFile).Any(line => line.StartsWith(username + ",")))
            {
                MessageBox.Show("שם המשתמש כבר קיים.");
                return;
            }

            string imageFolder = @"C:\\university_files\\pictures";
            Directory.CreateDirectory(imageFolder);

            string imageFileName = id + Path.GetExtension(selectedImagePathHead);
            string fullImagePath = Path.Combine(imageFolder, imageFileName);
            File.Copy(selectedImagePathHead, fullImagePath, true);

            // יצירת האובייקט של ראש המחלקה
            ExpertiseType expType = (ExpertiseType)Enum.Parse(typeof(ExpertiseType), expertise);
            HeadOfDepartment head = new HeadOfDepartment(id, fname, lname, phone, email, birthDate, expType, imageFileName);
            // הוספת קורסים שהוא מלמד
            foreach (string selected in checkListCoursesHead.CheckedItems)
            {
                var c = new Course { Name = selected };
                head.TeachingCourses.Add(c);
                university.Courses.Add(c);
            }

            head.Photo = Image.FromFile(fullImagePath);
            head.Stars = rnd.Next(1, 6);
            

            //הוספה למערכת ושמירה
            university.AssignObjectsToTracks();
            university.Heads.Add(head);
            university.AllUsers.Add(head);
            university.AssignRealObjectsToHead(head);
            if (!university.PopulateHeadData(head))
            {
                MessageBox.Show("שמירה לpop לא עבדה");
                return;
            }
            university.SaveAll();

            File.AppendAllText(userFile, $"{username},{password},{id},HeadOfDepartment{Environment.NewLine}");

            MessageBox.Show("נרשמת בהצלחה כראש מחלקה!");

            // חזרה אחורה
            linkBackFromHead_LinkClicked(null, null);
        }

        //מילוי הרשימות
        private void cmbExpertiseHead_SelectedIndexChanged(object sender, EventArgs e)
        {
            checkListCoursesHead.Items.Clear();

            if (cmbExpertiseHead.SelectedItem != null)
            {
                ExpertiseType expertise = (ExpertiseType)Enum.Parse(typeof(ExpertiseType), cmbExpertiseHead.SelectedItem.ToString());

                // מקבלת את כל המסלולים בהתמחות
                var tracks = Catalogs.ExpertiseCatalog.ExpertiseToTracks[expertise];

                // מחברת את כל הקורסים מכל המסלולים
                var allCourses = new HashSet<string>();
                foreach (var track in tracks)
                {
                    if (Catalogs.TrackCatalog.DefaultCourses.ContainsKey(track))
                    {
                        foreach (var course in Catalogs.TrackCatalog.DefaultCourses[track])
                            allCourses.Add(course.Name); // מונע כפילויות
                    }
                }

                foreach (var course in allCourses)
                    checkListCoursesHead.Items.Add(course);

            }
        }









        // ========================= Login ============================
        //כפתור התחברות
        private void btnLog_Click(object sender, EventArgs e)
        {
            //קריאה מהשדות בטופס
            string username = txbLogUser.Text.Trim();
            string password = logPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("יש למלא שם משתמש וסיסמה");
                return;
            }

            // קריאת כל השורות מהקובץ
            var lines = File.ReadAllLines("../../../users.txt");
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length != 4)
                    continue;

                //הפרטים מהשורה בקובץ
                string fileUsername = parts[0];
                string filePassword = parts[1];
                string fileId = parts[2];
                string type = parts[3];

                //משווים לפרטים בטופס
                if (username == fileUsername && password == filePassword)
                {
                    // טעינת האובייקט המלא לפי הסוג ופתיחת הטופס המתאים
                    if (type == "Student")
                    {
                        var student = university.Students.FirstOrDefault(s => s.Id == fileId);
                        if (student != null)
                        {
                            Form1 sf = new Form1(student);
                            sf.Show();
                            this.Hide();
                            return;
                        }
                    }
                    else if (type == "TA")
                    {
                        var ta = university.TAs.FirstOrDefault(t => t.Id == fileId);
                        if (ta != null)
                        {
                            TAForm tf = new TAForm(ta);
                            tf.Show();
                            this.Hide();
                            return;
                        }
                    }
                    else if (type == "Lecturer")
                    {
                        var lec = university.Lecturers.FirstOrDefault(l => l.Id == fileId);
                        if (lec != null)
                        {
                            LecturerForm lf = new LecturerForm(lec);
                            lf.Show();
                            this.Hide();
                            return;
                        }
                    }
                    else if (type == "HeadOfDepartment")
                    {
                        var head = university.Heads.FirstOrDefault(h => h.Id == fileId);
                        if (head != null)
                        {
                            HeadOfDepartmentFrom hf = new HeadOfDepartmentFrom(head);
                            hf.Show();
                            this.Hide();
                            return;
                        }
                        else
                            MessageBox.Show("null");
                    }
                }
            }

            // אם לא נמצאה התאמה
            MessageBox.Show("שם משתמש או סיסמה שגויים");
        }

    }
}