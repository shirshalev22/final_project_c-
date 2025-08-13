using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace finalProject
{
    public class TA : Student, ITeacher // student-ויורש מITeacher מתרגל- מממש את  
    {
        public static int Counter = 3000;
        public List<Course> TeachingCourses  { get; set; } // מימוש
        public List<Student> TeachingStudents { get; set; } //מימוש

        public TA(string id, string firstName, string lastName, string phone, string email, DateTime birthDate,TrackType track, string imagePath)
            : base(id, firstName, lastName, phone, email, birthDate,track, imagePath)
        {
            StudentNumber = $"T{Counter++}";
            TeachingCourses = new List<Course>();
            TeachingStudents = new List<Student>();
        }

        public TA(string id, string firstName, string lastName, TrackType track)//עזר ללשוניות של ראש מחלקה
        {
            this.Id = id;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Track = track;
            StudentNumber = $"T{Counter++}";
            TeachingCourses = new List<Course>();
            TeachingStudents = new List<Student>();
        }

        // הצגת קורסים
        public List<Course> GetMyCourses() => TeachingCourses ;

        // הצגת סטודנטים
        public List<Student> GetMyStudents() =>
            TeachingCourses .SelectMany(c => c.StudentList).Distinct().ToList();


        public override string ToString()
        {
            string teaching = string.Join(";", TeachingCourses.Select(c => c.Name));
            string students = string.Join(";", TeachingStudents.Select(s => $"{s.Id} - {s.FirstName} {s.LastName}"));
            return base.ToString() + $" | TeachingCourses: {teaching} | TeachingStudents: {students}";
        }

        //קריאה מקובץ ויצירת אובייקט
        public static TA FromString(string line)
        {
            var baseS = Student.FromString(line);
            if (baseS == null)
            {
                MessageBox.Show("סטודנט מחזיר ריק");
                return null;
            }

            var ta = new TA(baseS.Id, baseS.FirstName, baseS.LastName, baseS.Phone, baseS.Email, baseS.BirthDate, baseS.Track, baseS.ImageFileName)
            {
                StudentNumber = baseS.StudentNumber,
                Courses = baseS.Courses,
                CurrentCredits = baseS.CurrentCredits,
                TotalCredits = baseS.TotalCredits,
                Messages = baseS.Messages
            };


            var teachingPart = line.Split('|').FirstOrDefault(p => p.Contains("TeachingCourses"));
            if (!string.IsNullOrEmpty(teachingPart))
            {
                ta.TeachingCourses = teachingPart.Split(':')[1].Trim().Split(';')
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(name => new Course { Name = name.Trim() }).ToList();
            }


            var studentPart = line.Split('|').FirstOrDefault(p => p.Contains("TeachingStudents"));
            if (!string.IsNullOrEmpty(studentPart))
            {
                ta.TeachingStudents = studentPart.Split(':')[1].Trim().Split(';')
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(part =>
                    {
                        string idOnly = part.Trim().Split('-')[0].Trim(); // שואב רק את ה־Id בלי השם
                        return new Student { Id = idOnly };
                    }).ToList();
            }


            if (Program.Uni != null)
            {
                ta.TeachingStudents = ta.TeachingStudents
                    .Select(s => Program.Uni.Students.FirstOrDefault(real => real.Id == s.Id))
                    .Where(s => s != null)
                    .ToList();
            }

            return ta;
        }




    }


}


