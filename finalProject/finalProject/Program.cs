namespace finalProject
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        /// 

        public static University Uni = new University(); // משתנה גלובלי לגישה לכל המערכת

        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // שלב ראשון: טעינת כל הנתונים מהקבצים
            Uni.LoadAll();

            // הפעלת טופס ההתחברות/הרשמה
            Application.Run(new logAndRegForm());

            // שלב אחרון: שמירה של כל הנתונים לקבצים עם סגירת התוכנית
            Uni.SaveAll();
        }
    }
}