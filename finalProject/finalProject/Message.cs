using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Globalization;

namespace finalProject
{
    public class Message //הודעה
    {
        public string SenderName { get; set; } // שם השולח
        public string SenderType { get; set; } //סוג השולח
        public string Content { get; set; } //התוכן
        public DateTime Date {  get; set; }
        public bool IsFavorite { get; set; } //האם מועדף?

        //בנאי
        public Message(string senderType, string senderName, string content)
        {
            SenderType = senderType;
            SenderName = senderName;
            Content = content;
            Date = DateTime.Now;
            IsFavorite = false;
        }

        public void ToggleStar()
        {
            IsFavorite = !IsFavorite;
        }

        public override string ToString()
        {
            return $"[{Date}] From:{SenderType} - {SenderName} , Favorite:{(IsFavorite ? "Yes" : "No")} , Content:{Content}";
        }

        //הדפסה לאתר
        public string ToShow()
        {
            return $"{Content}           from: {SenderType} - {SenderName} [{Date}]";
        }

        

        public static Message FromString(string text)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(text)) return null;
                if (!text.StartsWith("[") || !text.Contains("]")) return null;

                // חילוץ תאריך
                int endDateIndex = text.IndexOf(']');
                string dateStr = text.Substring(1, endDateIndex - 1);

                // 🔧 שימוש בפורמט אחיד לתאריך
                if (!DateTime.TryParse(dateStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    return null;

                // שאר הטקסט אחרי הסוגריים
                string afterDate = text.Substring(endDateIndex + 1).Trim();

                int fromIndex = afterDate.IndexOf("From:");
                int favIndex = afterDate.IndexOf("Favorite:");
                int contentIndex = afterDate.IndexOf("Content:");

                if (fromIndex == -1 || favIndex == -1 || contentIndex == -1) return null;

                string senderFull = afterDate.Substring(fromIndex + 5, favIndex - (fromIndex + 5)).Trim().Trim().TrimEnd(' ', ',');                string[] senderSplit = senderFull.Split('-');
                if (senderSplit.Length < 2) return null;

                string senderType = senderSplit[0].Trim();
                string senderName = senderSplit[1].Trim();

                string favStr = afterDate.Substring(favIndex + 9, contentIndex - (favIndex + 9)).Trim();
                bool isFav = favStr.Equals("Yes", StringComparison.OrdinalIgnoreCase);

                string content = afterDate.Substring(contentIndex + 8).Trim();

                // יצירת האובייקט
                Message msg = new Message(senderType, senderName, content);
                msg.IsFavorite = isFav;
                msg.Date = date;

                return msg;
            }
            catch
            {
            return null;
            }
        }





    }
}
