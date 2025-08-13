using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace finalProject
{
    public class University //אוניברסיטה
    {
        // רשימות של כל סוגי המשתמשים
        public List<Student> Students { get; set; } = new List<Student>();
        public List<TA> TAs { get; set; } = new List<TA>();
        public List<Lecturer> Lecturers { get; set; } = new List<Lecturer>();
        public List<HeadOfDepartment> Heads { get; set; } = new List<HeadOfDepartment>();
        public List<Course> Courses { get; set; } = new List<Course>();
        public List<Track> Tracks { get; set; } = new List<Track>();
        public List<Person> AllUsers { get; set; } = new List<Person>(); //רשימת כל האנשים במערכת

        // שמירת את כל הנתונים לכל הקבצים המתאימים
        public void SaveAll()
        {
            SaveStudents();
            SaveTAs();
            SaveLecturers();
            SaveCourses();
            SaveTracks();
            SaveHeads();

        }
        // טעינת את כל הנתונים מהקבצים
        public void LoadAll()
        {
            AllUsers = new List<Person>();
            TAs = new List<TA>();

            LoadStudents();
            LoadTAs();
            LoadLecturers();
            LoadCourses();
            LoadTracks();
            LoadHeads();
            AssignAllHeadsObjects();
            InitializeUniversityFromCatalogs();
            AssignRealStudents();

        }

        // שמירת סטודנטים לקובץ
        public void SaveStudents()
        {
            string path = "../../../students.txt";
            List<string> lines = new List<string>();

            foreach (var student in Students)
            {
                lines.Add(student.ToString());
            }

            File.WriteAllLines(path, lines);
        }

        // טעינת סטודנטים מהקובץ
        public void LoadStudents()
        {
            Students.Clear();
            string file = "../../../students.txt";
            if (!File.Exists(file)) return;
            foreach (var line in File.ReadAllLines(file))
            {
                var s = Student.FromString(line);
                if (s != null)
                {
                    Students.Add(s);
                    AllUsers.Add(s);
                }
            }
            if (Students.Any())
                Student.Counter = Students
                            .Where(s => !string.IsNullOrWhiteSpace(s.StudentNumber) && s.StudentNumber.Length > 1)
                            .Max(s => int.Parse(s.StudentNumber.Substring(1))) + 1;


        }

        // שמירת מתרגלים לקובץ
        public void SaveTAs()
        {
            using StreamWriter sw = new("../../../tas.txt");
            foreach (var ta in TAs)
                sw.WriteLine(ta.ToString());
        }

        // טעינת מתרגלים מהקובץ
        public void LoadTAs()
        {
            TAs.Clear();
            string file = "../../../tas.txt";
            if (!File.Exists(file)) return;
            foreach (var line in File.ReadAllLines(file))
            {
                var ta = TA.FromString(line);
                if (ta != null)
                {
                    TAs.Add(ta);
                    AllUsers.Add(ta);
                }
            }
            if (TAs.Any(t => !string.IsNullOrWhiteSpace(t.StudentNumber) && t.StudentNumber.Length > 2))
            {
                TA.Counter = TAs
                    .Where(t => !string.IsNullOrWhiteSpace(t.StudentNumber) && t.StudentNumber.Length > 2)
                    .Max(t =>
                    {
                        string numPart = t.StudentNumber.Substring(2);
                        return int.TryParse(numPart, out int n) ? n : 0;
                    }) + 1;
            }
            else
            {
                TA.Counter = 1;
            }


        }


        // שמירת מרצים לקובץ
        public void SaveLecturers()
        {
            string path = "../../../lecturers.txt";
            using (StreamWriter writer = new StreamWriter(path))
            {
                foreach (Lecturer l in Lecturers)
                    writer.WriteLine(l.ToString());
            }
        }

        

        // טעינת מרצים מהקובץ
        public void LoadLecturers()
        {
            string path = "../../../lecturers.txt";
            if (!File.Exists(path)) return;

            foreach (string line in File.ReadAllLines(path))
            {
                Lecturer l = Lecturer.FromString(line);
                if (l != null)
                {
                    Lecturers.Add(l);
                    AllUsers.Add(l);
                }
            }
        }


        // שמירת ראשי מחלקות לקובץ
        public void SaveHeads()
        {
            string path = "../../../heads.txt";
            using (StreamWriter writer = new StreamWriter(path))
            {
                foreach (HeadOfDepartment h in Heads)
                    writer.WriteLine(h.ToString());
            }
        }

        // טעינת ראשי מחלקות מהקובץ
        public void LoadHeads()
        {
            string path = "../../../heads.txt";
            if (!File.Exists(path)) return;

            foreach (string line in File.ReadAllLines(path))
            {
                HeadOfDepartment h = HeadOfDepartment.FromString(line);
                if (h != null)
                {
                    Heads.Add(h);
                    AllUsers.Add(h);
                }
            }

        }




        // טעינת קורסים מהקובץ או מהקטלוג אם הקובץ לא קיים
        public void LoadCourses()
        {
            string path = "../../../courses.txt";
            if (!File.Exists(path) || new FileInfo(path).Length == 0)
                LoadCoursesFromCatalog();
            else
                Courses = File.ReadAllLines(path).Select(Course.FromString).ToList();
        }

        // טעינת קורסים מהקטלוג
        public void LoadCoursesFromCatalog()
        {
            Courses = Catalogs.TrackCatalog.DefaultCourses
                .SelectMany(pair => pair.Value)
                .GroupBy(c => c.Name)
                .Select(g => g.First())
                .ToList();
        }


        // טעינת מסלולים מהקובץ או יצירתם מהקטלוג אם הקובץ ריק
        public void LoadTracks()
        {
            string path = "../../../tracks.txt";

            // אם אין קובץ או שהוא ריק – טוענים מהקטלוג
            if (!File.Exists(path) || new FileInfo(path).Length == 0)
            {
                LoadTracksFromCatalog();
                SaveTracks(); 
                return;
            }

            // אחרת טוענים מהקובץ
            foreach (string line in File.ReadAllLines(path))
            {
                Track t = Track.FromString(line);
                if (t != null)
                    Tracks.Add(t);
            }
        }

        // טעינת מסלולים מהקטלוג
        private void LoadTracksFromCatalog()
        {
            foreach (var kvp in Catalogs.TrackCatalog.DefaultCourses)
            {
                TrackType trackType = kvp.Key;
                List<Course> courseList = kvp.Value;

                Track newTrack = new Track(trackType);
                newTrack.Courses = new List<Course>();

                foreach (var course in courseList)
                {
                    var realCourse = Courses.FirstOrDefault(c => c.Name == course.Name);
                    if (realCourse != null)
                        newTrack.Courses.Add(realCourse);
                    else
                    {
                        Courses.Add(course);
                        newTrack.Courses.Add(course);
                    }
                }

                if (!Tracks.Any(t => t.TrackType == trackType))
                    Tracks.Add(newTrack);
            }
        }


        // שיוך סטודנטים ומתרגלים למסלולים לפי סוג המסלול
        public void AssignObjectsToTracks()
        {
            foreach (var track in Tracks)
            {
                track.Students = Students
                    .Where(s => s.Track == track.TrackType)
                    .ToList();

                track.TAs = TAs
                    .Where(ta => ta.Track == track.TrackType)
                    .ToList();

            }
        }


        // שמירת מסלולים לקובץ
        public void SaveTracks()
        {
            using StreamWriter sw = new("../../../tracks.txt");
            foreach (var t in Tracks)
            {
                sw.WriteLine(t.ToString());
            }
        }


        // שמירת קורסים לקובץ
        public void SaveCourses()
        {
            using StreamWriter sw = new("../../../courses.txt");

            var uniqueCourses = Courses
                .Where(c => c != null && !string.IsNullOrWhiteSpace(c.Name))
                .GroupBy(c => c.Name.Trim())
                .Select(g => g.First())
                .Where(c => c.Credits > 0) // אפשר להוריד אם רוצים גם קורסים בלי נקז
                .ToList();

            foreach (var c in uniqueCourses)
                sw.WriteLine(c.ToDataString());
        }

        // טעינה בטוחה של קורסים ומסלולים מהקטלוג (אם חסרים)
        public void SafeInitializeFromCatalogs()
        {
            if (Courses.Count == 0)
                LoadCoursesFromCatalog();

            if (Tracks.Count == 0)
                LoadTracksFromCatalog();
        }


        // אתחול מסלולים וקורסים מהקטלוגים
        public void InitializeUniversityFromCatalogs()
        {
            foreach (var kvp in Catalogs.TrackCatalog.DefaultCourses)
            {
                TrackType trackType = kvp.Key;
                List<Course> catalogCourses = kvp.Value;

                // הוספת קורסים מהקטלוג לקורסים של האוניברסיטה (אם לא קיימים)
                foreach (var course in catalogCourses)
                {
                    if (!Courses.Any(c => c.Name == course.Name))
                        Courses.Add(new Course { Name = course.Name, Credits = course.Credits });
                }

                // יצירת המסלול אם לא קיים
                if (!Tracks.Any(t => t.TrackType == trackType))
                {
                    Track newTrack = new Track(trackType);
                    newTrack.Courses = new List<Course>();

                    foreach (var course in catalogCourses)
                    {
                        var realCourse = Courses.FirstOrDefault(c => c.Name == course.Name);
                        if (realCourse != null)
                            newTrack.Courses.Add(realCourse);
                        else
                        {
                            Courses.Add(course);
                            newTrack.Courses.Add(course);
                        }
                    }

                    Tracks.Add(newTrack);
                }
            }
        }

        // שיוך סטודנטים למרצים/מתרגלים/ראשי מחלקות לפי מזהה
        public void AssignRealStudents()
        {
            // שיוך סטודנטים למתרגלים
            foreach (var ta in TAs)
            {
                ta.TeachingStudents = ta.TeachingStudents
                    .Select(s => Students.FirstOrDefault(st => st.Id == s.Id))
                    .Where(s => s != null)
                    .ToList();

            }

            // שיוך סטודנטים למרצים
            foreach (var lec in Lecturers)
            {
                lec.TeachingStudents = lec.TeachingStudents
                    .Select(s => Students.FirstOrDefault(st => s.Id == s.Id))
                    .Where(s => s != null)
                    .ToList();
            }

            // שיוך סטודנטים לראשי מחלקה
            foreach (var head in Heads)
            {
                head.TeachingStudents = head.TeachingStudents
                    .Select(s => Students.FirstOrDefault(st => st.Id == s.Id))
                    .Where(s => s != null)
                    .ToList();
            }
        }

        // מילוי נתוני ראש מחלקה לפי ההתמחות שלו
        public bool PopulateHeadData(HeadOfDepartment head)
        {
            if (!Catalogs.ExpertiseCatalog.ExpertiseToTracks.TryGetValue(head.Expertise, out List<TrackType> trackTypes))
            {
                MessageBox.Show("לא נמצאו מסלולים עבור התמחות: " + head.Expertise);
                return false;
            }

            var matchingTracks = Tracks
                .Where(t => trackTypes.Contains(t.TrackType))
                .ToList();

            head.Tracks = matchingTracks;

            
            head.ExpertiseCourses = matchingTracks
                .SelectMany(t => t.Courses)
                .Distinct()
                .ToList();



            head.Students = matchingTracks
                .SelectMany(s => s.Students)
                .Distinct()
                .ToList();

            head.TAs = matchingTracks
                .SelectMany(t => t.TAs)
                .Distinct()
                .ToList();

            head.Lecturers = Lecturers
                .Where(l => l.Expertise == head.Expertise)
                .ToList();

            return true;
        }

        // שיוך אובייקטים לראש מחלקה
        public void AssignRealObjectsToHead(HeadOfDepartment h)
        {
            // קורסים שהוא מלמד
            if (h.TeachingCourses != null && h.TeachingCourses.Count > 0)
            {
                h.TeachingCourses = h.TeachingCourses
                    .Select(c => Courses.FirstOrDefault(x => x.Name == c.Name))
                    .Where(c => c != null)
                    .ToList();
            }

            //מסלולים בהתמחות
            h.Tracks = Tracks
                .Where(t => Catalogs.ExpertiseCatalog.ExpertiseToTracks[h.Expertise].Contains(t.TrackType))
                .ToList();

            if (h.Tracks == null || h.Tracks.Count == 0)
            {
                MessageBox.Show("אין מסלולים מתאימים להתמחות " + h.Expertise);
            }

            //קורסים של ההתמחות מתוך כל המסלולים
            h.ExpertiseCourses = h.Tracks
                .SelectMany(t => t.Courses)
                .Distinct()
                .ToList();

            if (h.ExpertiseCourses == null || h.ExpertiseCourses.Count == 0)
            {
                MessageBox.Show("לא נמצאו קורסים עבור ההתמחות של " + h.FirstName);
            }

            // סטודנטים
            if (h.Students != null && h.Students.Count > 0)
            {
                h.Students = h.Students
                    .Select(s => Students.FirstOrDefault(real => real.Id == s.Id))
                    .Where(s => s != null)
                    .ToList();
            }


            // מתרגלים 
            h.TAs.Clear(); 
            var tasFromTracks = h.Tracks
                .SelectMany(t => t.TAs)
                .Distinct()
                .ToList();

            foreach (var ta in tasFromTracks)
            {
                var realTA = TAs.FirstOrDefault(t => t.Id == ta.Id);
                if (realTA != null && !h.TAs.Any(t => t.Id == realTA.Id))
                    h.TAs.Add(realTA);
            }


            // מרצים לפי ההתמחות
            var lecturersFromExpertise = Lecturers
                .Where(l => l.Expertise == h.Expertise)
                .ToList();

            h.Lecturers = lecturersFromExpertise
                .Select(l => Lecturers.FirstOrDefault(real => real.Id == l.Id))
                .Where(l => l != null)
                .ToList();
        }


        // ביצוע שיוך והשלמה לכל ראשי המחלקות
        public void AssignAllHeadsObjects()
        {
            foreach (var head in Heads)
            {
                AssignRealObjectsToHead(head);
                PopulateHeadData(head);
            }
        }
    }
}



