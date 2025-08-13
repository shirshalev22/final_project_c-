using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace finalProject
{
    public abstract class Person // מחלקה אבסטרקטית שמייצגת אדם במערכת
    {
        public string Id { get; set; }      
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; } // לחישוב הגיל
        public string Phone { get; set; }   
        public string Email { get; set; }   
        public string ImageFileName { get; set; } // לשמירת נתיב בקובץ (כדי לדעת איזה תמונה של מי)
        public Image Photo { get; set; }
        public List<Message> Messages { get; set; } 

        public Person(string id, string firstName, string lastName, string phone, string email, DateTime birthDate, string imageFileName)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Phone = phone;
            Email = email;
            BirthDate = birthDate;
            ImageFileName = imageFileName;
            Messages = new List<Message>();
        }

        public Person()//בנאי
        {
            Messages = new List<Message>();
        }


        public int GetAge() // חישוב הגיל
        {
            int age = DateTime.Today.Year - BirthDate.Year;
            if (BirthDate > DateTime.Today.AddYears(-age))
                age--;
            return age;
        }


        public override string ToString()
        {
            string messages = string.Join(" | ", Messages.Where(m => m != null).Select(m => m.ToString()));

            return $"{FirstName} {LastName} ({Id}) | Phone: {Phone} | Email: {Email} | BirthDate: {BirthDate.ToShortDateString()} | ImageFileName: {ImageFileName} | Messages: {messages}";
        }

    }
}
