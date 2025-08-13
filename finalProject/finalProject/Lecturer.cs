using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace finalProject
{
    public class Lecturer : Person, ITeacher // Personויורש מ ITeacher מרצה, מממש את 
    {
        public static int Counter = 2000;
        public string EmployeeNumber { get; set; }
        public List<Course> TeachingCourses { get; set; } // (רשימת קורסים (מממש
        public List<Student> TeachingStudents { get; set; } // (רשימת סטודנטים (מממש
        public ExpertiseType Expertise { get; set; }
        public int Stars { get; set; }  // דירוג מסטודנטים

        //בנאי
        public Lecturer(string id, string firstName, string lastName, string phone, string email, DateTime birthDate,ExpertiseType expertise, string imagePath)
        : base(id, firstName, lastName, phone, email, birthDate, imagePath)
        {
            Expertise = expertise;
            EmployeeNumber = $"L{Counter++}";
            TeachingCourses = new List<Course>();
            TeachingStudents = new List<Student>();
        }

        public Lecturer(string id, string firstName, string lastName, ExpertiseType expertise)//עזר ללשוניות של ראש מחלקה
        {
            this.Id = id;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Expertise = expertise;
            EmployeeNumber = $"L{Counter++}";
            TeachingCourses = new List<Course>();
            TeachingStudents = new List<Student>();
        }

        // הצגת מסלולים
        public List<Course> GetMyCourses() => TeachingCourses;

        // הצגת סטודנטים
        public List<Student> GetMyStudents() =>
            TeachingCourses.SelectMany(c => c.StudentList).Distinct().ToList();


        public override string ToString()
        {
            string courses = string.Join(";", TeachingCourses.Select(c => c.Name));
            string students = string.Join(";", TeachingStudents.Select(s => $"{s.Id}-{s.FirstName} {s.LastName}"));
            return base.ToString() +
                   $" | Stars:{Stars}" +
                   $" | EmployeeNumber:{EmployeeNumber}" +
                   $" | Expertise:{Expertise}" +
                   $" | TeachingCourses:{courses}" +
                   $" | TeachingStudents:{students}";
        }



        //קריאה שורות מקובץ ויצירת אובייקט
        public static Lecturer FromString(string line)
        {
            try
            {
                string[] parts = line.Split('|');

                // 1. חילוץ שם ו־ID
                string[] basic = parts[0].Trim().Split('(', ')');
                string[] name = basic[0].Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string firstName = name[0];
                string lastName = string.Join(" ", name.Skip(1));
                string id = basic.Length > 1 ? basic[1].Trim() : "";

                // 2. משתנים לאיסוף נתונים
                string phone = "", email = "", imageFileName = "";
                DateTime birthDate = DateTime.MinValue;
                ExpertiseType expertise = default;
                List<Course> teachingCourses = new();
                List<Student> teachingStudents = new();
                List<Message> messages = new();

                // 3. חילוץ שאר הערכים
                foreach (string part in parts)
                {

                    if (part.Contains("Phone")) phone = part.Split(':')[1].Trim();
                    if (part.Contains("Email")) email = part.Split(':')[1].Trim();
                    if (part.Contains("BirthDate")) birthDate = DateTime.Parse(part.Split(':')[1].Trim());
                    if (part.Contains("ImageFileName")) imageFileName = part.Substring(part.IndexOf(':') + 1).Trim();

                    if (part.Trim().StartsWith("Expertise:"))
                    {
                        string expertiseStr = part.Split(':')[1].Trim();
                        if (!Enum.TryParse(expertiseStr, out expertise))
                        {
                            MessageBox.Show($"שגיאה: התמחות '{expertiseStr}' לא תקינה למרצה עם ID: {id}");
                            return null;
                        }
                    }

                    if (part.Contains("TeachingCourses"))
                    {
                        teachingCourses = part.Split(':')[1].Trim()
                            .Split(';', StringSplitOptions.RemoveEmptyEntries)
                            .Select(name => new Course { Name = name.Trim() })
                            .ToList();
                    }

                    if (part.Contains("TeachingStudents"))
                    {
                        teachingStudents = part.Split(':')[1].Trim()
                            .Split(';', StringSplitOptions.RemoveEmptyEntries)
                            .Select(partStr =>
                            {
                                string studentId = partStr.Split('-')[0].Trim();
                                return new Student { Id = studentId };
                            })
                            .ToList();
                    }





                    if (part.Contains("Messages"))
                    {
                        string allMsgs = part.Substring(part.IndexOf("Messages:") + "Messages:".Length).Trim();
                        messages = allMsgs
                            .Split(new[] { " || " }, StringSplitOptions.None)
                            .Where(x => !string.IsNullOrWhiteSpace(x))
                            .Select(msg => Message.FromString(msg))
                            .ToList();

                    }
                }

                // 4. יצירת האובייקט
                var lecturer = new Lecturer(id, firstName, lastName, phone, email, birthDate, expertise, imageFileName)
                {
                    TeachingCourses = teachingCourses,
                    TeachingStudents = teachingStudents,
                    Messages = messages
                };

                // 5. שיוך הסטודנטים האמיתיים לפי ID
                if (Program.Uni != null)
                {
                    lecturer.TeachingStudents = lecturer.TeachingStudents
                        .Select(s => Program.Uni.Students.FirstOrDefault(real => real.Id == s.Id))
                        .Where(s => s != null)
                        .ToList();
                }

                return lecturer;
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בקריאת Lecturer: " + ex.Message);
                return null;
            }
        }


    }
}
