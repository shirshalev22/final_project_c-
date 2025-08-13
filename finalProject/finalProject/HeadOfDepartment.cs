using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace finalProject
{
    public class HeadOfDepartment : Lecturer // ראש מחלקה- יורש ממרצה
    {
        public static int Counter = 4000;
        public List<Track> Tracks { get; set; }       // מסלולים
        public List<Lecturer> Lecturers { get; set; }  // מרצים
        public List<TA> TAs { get; set; }              // מתרגלים
        public List<Student> Students { get; set; }    // סטודנטים
        public List<Course> ExpertiseCourses { get; set; } //קורסים בהתמחות


        //בנאי 
        public HeadOfDepartment(string id, string firstName, string lastName, string phone, string email, DateTime birthDate, ExpertiseType expertise, string imagePath)
        : base(id, firstName, lastName, phone, email, birthDate, expertise, imagePath)
        {
            TeachingCourses = new List<Course>();
            ExpertiseCourses = new List<Course>();
            Students = new List<Student>();
            Tracks = new List<Track>();
            Lecturers = new List<Lecturer>();
            TAs = new List<TA>();
        }

        public void AssignStudentsFromUniversity(University uni)
        {
            this.Students = uni.Students
                .Where(s => this.Tracks.Any(t => t.TrackType == s.Track))
                .ToList();
        }


        public void PopulateAllExpertiseLists(List<Student> allStudents, List<Lecturer> allLecturers, List<TA> allTAs)
        {
            Students = allStudents.Where(s => s.Track.ToString() == this.Expertise.ToString()).ToList();
            Lecturers = allLecturers.Where(l => l.Expertise == this.Expertise).ToList();
            TAs = allTAs.Where(t => t.Track.ToString() == this.Expertise.ToString()).ToList();
        }




        // ניהול מסלולים
        public void AddTrack(Track t) => Tracks.Add(t);
        public void RemoveTrack(Track t) => Tracks.Remove(t);


        // ניהול מרצים
        public void AddLecturer(Lecturer l) => Lecturers.Add(l);
        public void RemoveLecturer(Lecturer l) => Lecturers.Remove(l);


        // ניהול מתרגלים
        public void AddTA(TA t) => TAs.Add(t);
        public void RemoveTA(TA t) => TAs.Remove(t);


        // ניהול סטודנטים
        public void AddStudent(Student s) => Students.Add(s);
        public void RemoveStudent(Student s) => Students.Remove(s);

        



        // צירוף  סטודנט למסלול
        public void AssignStudentToTrack(Student s, Track t)
        {
            if (!t.Students.Contains(s))
                t.Students.Add(s);
        }

        public override string ToString()
        {
            string teaching = string.Join(";", TeachingCourses.Select(c => c.Name));
            string trackList = string.Join(";", Tracks.Select(t => t.TrackType));
            string expertiseCourses = string.Join(";", ExpertiseCourses.Select(c => c.Name));

            string students = string.Join(";", Students.Select(s => $"{s.Id}-{s.FirstName} {s.LastName}"));
            string lecturers = string.Join(";", Lecturers.Select(l => $"{l.Id}-{l.FirstName} {l.LastName}"));
            string tas = string.Join(";", TAs.Select(t => $"{t.Id}-{t.FirstName} {t.LastName}"));

            return base.ToString() +
                   $" | TrackList:{trackList}" +
                   $" | ExpertiseCourses:{expertiseCourses}" +
                   $" | Students:{students}" +
                   $" | Lecturers:{lecturers}" +
                   $" | TAs:{tas}";
        }


        //קריאה שורות מקובץ ויצירת אובייקט
        public static HeadOfDepartment FromString(string line)
        {

            var l = Lecturer.FromString(line);
            if (l == null)
            {
                MessageBox.Show("שגיאה: המרצה הבסיסי (Lecturer) הוא null בעת יצירת ראש מחלקה");
                return null;
            }

            var h = new HeadOfDepartment(
                l.Id, l.FirstName, l.LastName, l.Phone, l.Email, l.BirthDate, l.Expertise, l.ImageFileName)
            {
                EmployeeNumber = l.EmployeeNumber,
                Stars = l.Stars,
                TeachingCourses = l.TeachingCourses,
                Messages = l.Messages
            };

            // ניתוח שאר השדות
            foreach (string part in line.Split('|'))
            {
                if (part.Contains("TrackList"))
                {
                    h.Tracks = part.Split(':')[1].Trim().Split(';')
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(name => new Track((TrackType)Enum.Parse(typeof(TrackType), name.Trim())))
                        .ToList();
                }

                if (part.Contains("ExpertiseCourses"))
                {
                    h.ExpertiseCourses = part.Split(':')[1].Trim().Split(';')
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(name => new Course { Name = name.Trim() })
                        .ToList();
                }

                if (part.Contains("Students"))
                {
                    var studentIds = part.Split(':')[1].Trim().Split(';')
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(p => p.Split('-')[0].Trim()) 
                        .ToList();

                    h.Students = studentIds
                        .Select(id => Program.Uni.Students.FirstOrDefault(s => s.Id == id))
                        .Where(s => s != null)
                        .ToList();

                }

                if (part.Contains("Lecturers"))
                {
                    var lecturerIds = part.Split(':')[1].Trim().Split(';')
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(p => p.Split('-')[0].Trim())
                        .ToList();

                    h.Lecturers = lecturerIds
                        .Select(id => Program.Uni.Lecturers.FirstOrDefault(lr => lr.Id == id))
                        .Where(lr => lr != null)
                        .ToList();
                }

                if (part.Contains("TAs"))
                {
                    var taIds = part.Split(':')[1].Trim().Split(';')
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(p => p.Split('-')[0].Trim())
                        .ToList();

                    h.TAs = taIds
                        .Select(id => Program.Uni.TAs.FirstOrDefault(t => t.Id == id))
                        .Where(t => t != null)
                        .ToList();
                }
            }

            return h;
        }

    }
}
