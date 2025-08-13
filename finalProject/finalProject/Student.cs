using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace finalProject
{
    public class Student : Person // person-תלמיד, יורש מ
    {
        public static int Counter = 1000; //משתנה סטטי לחישוב מספר סטודנט
        public string StudentNumber { get; set; }           
        public List<Course> Courses { get; set; } //רשימת קורסים
        public double CurrentCredits { get; set; }  //נקס נוכחי        
        public double TotalCredits { get; set; } //נקס כולל
        public TrackType Track { get; set; } //מסלול 

        //בנאי
        public Student(string id, string firstName, string lastName, string phone, string email, DateTime birthDate,TrackType track, string imagePath)
        : base(id, firstName, lastName , phone, email, birthDate ,imagePath)
        {
            Track = track;
            StudentNumber = $"S{Counter++}";
            Courses = new List<Course>();
        }

        public Student(string id, string firstName, string lastName, TrackType track)//עזר ללשוניות של ראש מחלקה
        {
            this.Id = id;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Track = track;
            StudentNumber = $"S{Counter++}";
            Courses = new List<Course>();
        }

        public Student() { } //עזר



        // הצגת הקורסים
        public List<Course> GetMyCourses() =>
            Courses.Distinct().ToList();


        public override string ToString()
        {
            string courses = string.Join(";", Courses?.Select(c => c.Name) ?? new List<string>());

            return base.ToString() +
                   $" | StudentNumber: {StudentNumber} | Track: {Track} | CurrentCredits: {CurrentCredits} | TotalCredits: {TotalCredits} | " +
                   $"Courses: {courses}";
        }


        //קריאה מקובץ ויצירת אובייקט
        public static Student FromString(string line)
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
                string phone = "", email = "", imageFileName = "", studentNumber = "";
                DateTime birthDate = DateTime.MinValue;
                double currentCredits = 0, totalCredits = 0;
                bool hasTrack = false;
                TrackType track = TrackType.SoftwareEngineering; 

                List<Course> courses = new();
                List<Message> messages = new();

                // 3. חילוץ שאר הערכים
                foreach (string part in parts)
                {
                    if (part.Contains("Phone")) phone = part.Split(':')[1].Trim();
                    if (part.Contains("Email")) email = part.Split(':')[1].Trim();
                    if (part.Contains("BirthDate")) birthDate = DateTime.Parse(part.Split(':')[1].Trim());
                    if (part.Contains("ImageFileName")) imageFileName = part.Substring(part.IndexOf(':') + 1).Trim();
                    if (part.Contains("StudentNumber")) studentNumber = part.Split(':')[1].Trim();
                    if (part.Contains("CurrentCredits")) currentCredits = double.Parse(part.Split(':')[1].Trim());
                    if (part.Contains("TotalCredits")) totalCredits = double.Parse(part.Split(':')[1].Trim());


                    if (part.Contains("Courses"))
                    {
                        courses = part.Split(':')[1].Trim()
                            .Split(';', StringSplitOptions.RemoveEmptyEntries)
                            .Select(courseName => new Course { Name = courseName.Trim() })
                            .ToList();
                    }

                    if (part.Contains("Track"))
                    {
                        string trackStr = part.Split(':')[1].Trim();
                        if (Enum.TryParse(trackStr, out track))
                            hasTrack = true;
                        else
                        {
                            MessageBox.Show($"שגיאה: המסלול '{trackStr}' לא תקין בשורת הסטודנט עם ID: {id}");
                            return null;
                        }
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

                if (!hasTrack)
                {
                    MessageBox.Show("שגיאה: לא נמצא שדה מסלול תקין בשורת הסטודנט עם ID: " + id);
                    return null;
                }

                // 4. יצירת אובייקט הסטודנט
                return new Student(id, firstName, lastName, phone, email, birthDate, track, imageFileName)
                {
                    StudentNumber = studentNumber,
                    CurrentCredits = currentCredits,
                    TotalCredits = totalCredits,
                    Courses = courses,
                    Messages = messages
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בקריאת סטודנט: " + ex.Message);
                return null;
            }
        }



    }




}

