using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace finalProject
{
    public class Course
    {
        public string Name { get; set; } // שם הקורס
        public List<Student> StudentList { get; set; } // רשימת סטודנטים
        public int Credits { get; set; } // נקודות זכות
        public TrackType TrackType { get; set; }


        public Course()
        {
            StudentList = new List<Student>();
        }

        public Course(string name)
        {
            Name = name;
        }

        public override string ToString()
        {
            return Name;
        }


        public string ToDataString()
        {
            string students = string.Join(";", StudentList.Select(s => s.Id));
            return $"Course: {Name} | Credits: {Credits} | Students: {students}";
        }




        public static Course FromString(string line)
        {
            try
            {
                var parts = line.Split('|');
                if (parts.Length < 2)
                {
                    MessageBox.Show("שורת קורס לא תקינה: " + line);
                    return null;
                }

                string name = parts[0].Split(':')[1].Trim();
                int credits = int.Parse(parts[1].Split(':')[1].Trim());

                Course c = new Course { Name = name, Credits = credits };

                // ניתוח רשימת הסטודנטים (אם קיימת)
                if (parts.Length > 2 && parts[2].Contains("Students"))
                {
                    string[] studentsSplit = parts[2].Split(':');
                    if (studentsSplit.Length > 1)
                    {
                        string studentsPart = studentsSplit[1].Trim();

                        if (!string.IsNullOrEmpty(studentsPart))
                        {
                            var ids = studentsPart.Split(';');
                            foreach (var id in ids)
                            {
                                string trimmedId = id.Trim();
                                if (string.IsNullOrWhiteSpace(trimmedId))
                                    continue;

                                var student = Program.Uni.Students.FirstOrDefault(s => s.Id == trimmedId);
                                if (student != null)
                                {
                                    c.StudentList.Add(student);
                                    continue;
                                }

                                var ta = Program.Uni.TAs.FirstOrDefault(t => t.Id == trimmedId);
                                if (ta != null)
                                {
                                    c.StudentList.Add(ta);
                                }
                            }
                        }
                    }
                }

                return c;
            }
            catch
            {
                MessageBox.Show("שגיאה בקריאת קורס מ־FromString");
                return null;
            }
        }
    }
}
