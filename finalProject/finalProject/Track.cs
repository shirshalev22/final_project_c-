using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace finalProject
{
    public class Track //מסלול
    {


        public TrackType TrackType { get; set; }
        public List<Course> Courses { get; set; }
        public List<Student> Students { get; set; }
        public List<TA> TAs { get; set; }
        public List<Lecturer> Lecturers { get; set; }
        public int Credits { get; set; }

        // בנאי מלא
        public Track(TrackType trackType)
        {
            TrackType = trackType;

            Courses = Catalogs.TrackCatalog.DefaultCourses[trackType]
                .ToList();  


            Students = new List<Student>();
            TAs = new List<TA>();
            Lecturers = new List<Lecturer>();
            Credits = Courses.Sum(c => c.Credits);

        }

        public void CalculateCredits()
        {
            Credits = Courses.Sum(c => c.Credits);
        }

        public override string ToString()
        {
            CalculateCredits();

            string coursesStr = string.Join(";", Courses.Select(c => c.Name));
            string studentsStr = string.Join(";", Students.Select(s => s.Id));
            string tasStr = string.Join(";", TAs.Select(t => t.Id));
            string lecturersStr = string.Join(";", Lecturers.Select(l => l.Id));


            return $"TrackType:{TrackType}|" +
                   $"Courses:{coursesStr}|" +
                   $"Students:{studentsStr}|" +
                   $"TAs:{tasStr}|" +
                   $"Lecturers:{lecturersStr}|" +
                   $"TotalCredits:{Credits}";
        }

        public static Track FromString(string line)
        {
            University uni = Program.Uni;

            if (string.IsNullOrWhiteSpace(line))
                return null;

            var parts = line.Split('|')
                .Select(p => p.Split(':'))
                .Where(p => p.Length >= 2)
                .ToDictionary(p => p[0].Trim(), p => p[1].Trim());

            if (!Enum.TryParse(parts["TrackType"], out TrackType trackType))
                return null;

            Track track = new Track(trackType);

            // קורסים מטופלים בבנאי או בהמשך...

            // סטודנטים
            if (parts.TryGetValue("Students", out string studentsStr))
            {
                track.Students = studentsStr.Split(';', StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => uni.Students.FirstOrDefault(s => s.Id == id.Trim()))
                    .Where(s => s != null)
                    .ToList();
            }

            // מתרגלים
            if (parts.TryGetValue("TAs", out string tasStr))
            {
                track.TAs = tasStr.Split(';', StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => uni.TAs.FirstOrDefault(t => t.Id == id.Trim()))
                    .Where(t => t != null)
                    .ToList();
            }

            // מרצים
            if (parts.TryGetValue("Lecturers", out string lecturersStr))
            {
                track.Lecturers = lecturersStr.Split(';', StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => uni.Lecturers.FirstOrDefault(l => l.Id == id.Trim()))
                    .Where(l => l != null)
                    .ToList();
            }

            // נקודות זכות
            if (parts.TryGetValue("TotalCredits", out string creditsStr) && int.TryParse(creditsStr, out int credits))
                track.Credits = credits;
            else
                track.Credits = track.Courses.Sum(c => c.Credits);

            return track;
        }

    }




}

