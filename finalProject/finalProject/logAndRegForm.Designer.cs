namespace finalProject
{
    partial class logAndRegForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlLogin = new Panel();
            linkGoReg = new LinkLabel();
            linkLabel1 = new LinkLabel();
            btnLog = new Button();
            logPassword = new TextBox();
            txbLogUser = new TextBox();
            label3 = new Label();
            lbLogin = new Label();
            pnlReg = new Panel();
            checkedListCoursesHead = new TabControl();
            tabStudent = new TabPage();
            linkBackFromStudent = new LinkLabel();
            btnSignUpStudent = new Button();
            btnChooseImageStudent = new Button();
            picStudent = new PictureBox();
            lblTrackStudent = new Label();
            cmbTrackStudent = new ComboBox();
            label1 = new Label();
            dtpBirthStudent = new DateTimePicker();
            txbPhoneStudent = new TextBox();
            txbEmailStudent = new TextBox();
            txbPassStudent = new TextBox();
            txbLNameStudent = new TextBox();
            txbUserStudent = new TextBox();
            txbFNameStudent = new TextBox();
            txbIdStudent = new TextBox();
            tabTA = new TabPage();
            checkedListCoursesTA = new CheckedListBox();
            lblTeachingTA = new Label();
            lblTrackTA = new Label();
            lblBirthTA = new Label();
            linkBackFromTA = new LinkLabel();
            btnSignUpTA = new Button();
            btnChooseImageTA = new Button();
            picTA = new PictureBox();
            cmbTrackTA = new ComboBox();
            dtpBirthTA = new DateTimePicker();
            txbEmailTA = new TextBox();
            txbLNameTA = new TextBox();
            txbPhoneTA = new TextBox();
            txbFNameTA = new TextBox();
            txbUserTA = new TextBox();
            txbIdTA = new TextBox();
            txbPassTA = new TextBox();
            tabLecturer = new TabPage();
            checkedListCoursesLecturer = new CheckedListBox();
            lblExpertiseLecturer = new Label();
            cmbExpertiseLecturer = new ComboBox();
            lblTeachingLecturer = new Label();
            lblBirthLecturer = new Label();
            linkBackFromLecturer = new LinkLabel();
            btnSignUpLecturer = new Button();
            btnChooseImageLecturer = new Button();
            picLecturer = new PictureBox();
            dtpBirthLecturer = new DateTimePicker();
            txbUserLecturer = new TextBox();
            txbEmailLecturer = new TextBox();
            txbIdLecturer = new TextBox();
            txbLNameLecturer = new TextBox();
            txbPhoneLecturer = new TextBox();
            txbFNameLecturer = new TextBox();
            txbPassLecturer = new TextBox();
            tabHead = new TabPage();
            lblTeachingCoursesHead = new Label();
            checkListCoursesHead = new CheckedListBox();
            cmbExpertiseHead = new ComboBox();
            lblExpertiseHead = new Label();
            lblBirthHead = new Label();
            linkBackFromHead = new LinkLabel();
            picHead = new PictureBox();
            btnChooseImageHead = new Button();
            btnSignUpHead = new Button();
            dtpBirthHead = new DateTimePicker();
            txbFNameHead = new TextBox();
            txbUserHead = new TextBox();
            txbPassHead = new TextBox();
            txbEmailHead = new TextBox();
            txbPhoneHead = new TextBox();
            txbLNameHead = new TextBox();
            txbIdHead = new TextBox();
            pnlLogin.SuspendLayout();
            pnlReg.SuspendLayout();
            checkedListCoursesHead.SuspendLayout();
            tabStudent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picStudent).BeginInit();
            tabTA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTA).BeginInit();
            tabLecturer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLecturer).BeginInit();
            tabHead.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picHead).BeginInit();
            SuspendLayout();
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = Color.FromArgb(153, 153, 153);
            pnlLogin.Controls.Add(linkGoReg);
            pnlLogin.Controls.Add(linkLabel1);
            pnlLogin.Controls.Add(btnLog);
            pnlLogin.Controls.Add(logPassword);
            pnlLogin.Controls.Add(txbLogUser);
            pnlLogin.Controls.Add(label3);
            pnlLogin.Controls.Add(lbLogin);
            pnlLogin.Location = new Point(12, 12);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(747, 409);
            pnlLogin.TabIndex = 0;
            // 
            // linkGoReg
            // 
            linkGoReg.AutoSize = true;
            linkGoReg.ForeColor = Color.FromArgb(129, 60, 125);
            linkGoReg.LinkColor = Color.FromArgb(129, 60, 125);
            linkGoReg.Location = new Point(268, 334);
            linkGoReg.Name = "linkGoReg";
            linkGoReg.Size = new Size(245, 15);
            linkGoReg.TabIndex = 8;
            linkGoReg.TabStop = true;
            linkGoReg.Text = "Don't have an account? Click here to register.";
            linkGoReg.LinkClicked += linkGoReg_LinkClicked;
            // 
            // linkLabel1
            // 
            linkLabel1.Location = new Point(0, 0);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(100, 23);
            linkLabel1.TabIndex = 9;
            // 
            // btnLog
            // 
            btnLog.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLog.ForeColor = Color.FromArgb(129, 60, 125);
            btnLog.Location = new Point(345, 275);
            btnLog.Name = "btnLog";
            btnLog.Size = new Size(88, 40);
            btnLog.TabIndex = 6;
            btnLog.Text = "Log in";
            btnLog.UseVisualStyleBackColor = true;
            btnLog.Click += btnLog_Click;
            // 
            // logPassword
            // 
            logPassword.ForeColor = Color.FromArgb(129, 60, 125);
            logPassword.Location = new Point(312, 212);
            logPassword.Name = "logPassword";
            logPassword.Size = new Size(152, 23);
            logPassword.TabIndex = 5;
            logPassword.Text = "Password";
            // 
            // txbLogUser
            // 
            txbLogUser.ForeColor = Color.FromArgb(129, 60, 125);
            txbLogUser.Location = new Point(312, 152);
            txbLogUser.Name = "txbLogUser";
            txbLogUser.Size = new Size(152, 23);
            txbLogUser.TabIndex = 4;
            txbLogUser.Text = "User name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(212, 251);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 2;
            // 
            // lbLogin
            // 
            lbLogin.AutoSize = true;
            lbLogin.Font = new Font("Segoe UI Semibold", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbLogin.ForeColor = Color.FromArgb(129, 60, 125);
            lbLogin.Location = new Point(312, 42);
            lbLogin.Name = "lbLogin";
            lbLogin.Size = new Size(150, 65);
            lbLogin.TabIndex = 0;
            lbLogin.Text = "Login";
            // 
            // pnlReg
            // 
            pnlReg.BackColor = Color.FromArgb(153, 153, 153);
            pnlReg.Controls.Add(checkedListCoursesHead);
            pnlReg.Location = new Point(15, 12);
            pnlReg.Name = "pnlReg";
            pnlReg.Size = new Size(744, 409);
            pnlReg.TabIndex = 3;
            // 
            // checkedListCoursesHead
            // 
            checkedListCoursesHead.Controls.Add(tabStudent);
            checkedListCoursesHead.Controls.Add(tabTA);
            checkedListCoursesHead.Controls.Add(tabLecturer);
            checkedListCoursesHead.Controls.Add(tabHead);
            checkedListCoursesHead.Location = new Point(3, 3);
            checkedListCoursesHead.Name = "checkedListCoursesHead";
            checkedListCoursesHead.SelectedIndex = 0;
            checkedListCoursesHead.Size = new Size(738, 391);
            checkedListCoursesHead.TabIndex = 0;
            // 
            // tabStudent
            // 
            tabStudent.BackColor = Color.FromArgb(153, 153, 153);
            tabStudent.Controls.Add(linkBackFromStudent);
            tabStudent.Controls.Add(btnSignUpStudent);
            tabStudent.Controls.Add(btnChooseImageStudent);
            tabStudent.Controls.Add(picStudent);
            tabStudent.Controls.Add(lblTrackStudent);
            tabStudent.Controls.Add(cmbTrackStudent);
            tabStudent.Controls.Add(label1);
            tabStudent.Controls.Add(dtpBirthStudent);
            tabStudent.Controls.Add(txbPhoneStudent);
            tabStudent.Controls.Add(txbEmailStudent);
            tabStudent.Controls.Add(txbPassStudent);
            tabStudent.Controls.Add(txbLNameStudent);
            tabStudent.Controls.Add(txbUserStudent);
            tabStudent.Controls.Add(txbFNameStudent);
            tabStudent.Controls.Add(txbIdStudent);
            tabStudent.Location = new Point(4, 24);
            tabStudent.Name = "tabStudent";
            tabStudent.Padding = new Padding(3);
            tabStudent.Size = new Size(730, 363);
            tabStudent.TabIndex = 0;
            tabStudent.Text = "Student";
            // 
            // linkBackFromStudent
            // 
            linkBackFromStudent.AutoSize = true;
            linkBackFromStudent.LinkColor = Color.FromArgb(129, 60, 125);
            linkBackFromStudent.Location = new Point(13, 3);
            linkBackFromStudent.Name = "linkBackFromStudent";
            linkBackFromStudent.Size = new Size(76, 15);
            linkBackFromStudent.TabIndex = 14;
            linkBackFromStudent.TabStop = true;
            linkBackFromStudent.Text = "Back to login";
            linkBackFromStudent.LinkClicked += linkBackFromStudent_LinkClicked;
            // 
            // btnSignUpStudent
            // 
            btnSignUpStudent.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSignUpStudent.ForeColor = Color.FromArgb(129, 60, 125);
            btnSignUpStudent.Location = new Point(527, 112);
            btnSignUpStudent.Name = "btnSignUpStudent";
            btnSignUpStudent.Size = new Size(97, 42);
            btnSignUpStudent.TabIndex = 13;
            btnSignUpStudent.Text = "Sign up";
            btnSignUpStudent.UseVisualStyleBackColor = true;
            btnSignUpStudent.Click += btnSignUpStudent_Click;
            // 
            // btnChooseImageStudent
            // 
            btnChooseImageStudent.ForeColor = Color.FromArgb(129, 60, 125);
            btnChooseImageStudent.Location = new Point(291, 147);
            btnChooseImageStudent.Name = "btnChooseImageStudent";
            btnChooseImageStudent.Size = new Size(151, 23);
            btnChooseImageStudent.TabIndex = 12;
            btnChooseImageStudent.Text = "Choose a profile picture";
            btnChooseImageStudent.UseVisualStyleBackColor = true;
            btnChooseImageStudent.Click += btnChooseImageStudent_Click;
            // 
            // picStudent
            // 
            picStudent.BorderStyle = BorderStyle.FixedSingle;
            picStudent.Location = new Point(291, 197);
            picStudent.Name = "picStudent";
            picStudent.Size = new Size(151, 140);
            picStudent.TabIndex = 11;
            picStudent.TabStop = false;
            // 
            // lblTrackStudent
            // 
            lblTrackStudent.AutoSize = true;
            lblTrackStudent.ForeColor = Color.FromArgb(129, 60, 125);
            lblTrackStudent.Location = new Point(527, 36);
            lblTrackStudent.Name = "lblTrackStudent";
            lblTrackStudent.Size = new Size(103, 15);
            lblTrackStudent.TabIndex = 10;
            lblTrackStudent.Text = "Choose your track";
            // 
            // cmbTrackStudent
            // 
            cmbTrackStudent.FormattingEnabled = true;
            cmbTrackStudent.Location = new Point(509, 57);
            cmbTrackStudent.Name = "cmbTrackStudent";
            cmbTrackStudent.Size = new Size(131, 23);
            cmbTrackStudent.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(129, 60, 125);
            label1.Location = new Point(113, 306);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 8;
            label1.Text = "Date birth";
            // 
            // dtpBirthStudent
            // 
            dtpBirthStudent.CalendarForeColor = Color.FromArgb(129, 60, 125);
            dtpBirthStudent.CalendarMonthBackground = Color.FromArgb(129, 60, 125);
            dtpBirthStudent.CalendarTitleBackColor = Color.FromArgb(129, 60, 125);
            dtpBirthStudent.CalendarTitleForeColor = Color.FromArgb(129, 60, 125);
            dtpBirthStudent.CalendarTrailingForeColor = Color.FromArgb(129, 60, 125);
            dtpBirthStudent.Location = new Point(51, 324);
            dtpBirthStudent.Name = "dtpBirthStudent";
            dtpBirthStudent.Size = new Size(200, 23);
            dtpBirthStudent.TabIndex = 7;
            // 
            // txbPhoneStudent
            // 
            txbPhoneStudent.ForeColor = Color.FromArgb(129, 60, 125);
            txbPhoneStudent.Location = new Point(79, 197);
            txbPhoneStudent.Name = "txbPhoneStudent";
            txbPhoneStudent.Size = new Size(122, 23);
            txbPhoneStudent.TabIndex = 6;
            txbPhoneStudent.Text = "Phone number";
            // 
            // txbEmailStudent
            // 
            txbEmailStudent.ForeColor = Color.FromArgb(129, 60, 125);
            txbEmailStudent.Location = new Point(79, 259);
            txbEmailStudent.Name = "txbEmailStudent";
            txbEmailStudent.Size = new Size(122, 23);
            txbEmailStudent.TabIndex = 5;
            txbEmailStudent.Text = "Email";
            // 
            // txbPassStudent
            // 
            txbPassStudent.ForeColor = Color.FromArgb(129, 60, 125);
            txbPassStudent.Location = new Point(301, 82);
            txbPassStudent.Name = "txbPassStudent";
            txbPassStudent.Size = new Size(122, 23);
            txbPassStudent.TabIndex = 4;
            txbPassStudent.Text = "Password";
            // 
            // txbLNameStudent
            // 
            txbLNameStudent.ForeColor = Color.FromArgb(129, 60, 125);
            txbLNameStudent.Location = new Point(79, 138);
            txbLNameStudent.Name = "txbLNameStudent";
            txbLNameStudent.Size = new Size(122, 23);
            txbLNameStudent.TabIndex = 3;
            txbLNameStudent.Text = "Last name";
            // 
            // txbUserStudent
            // 
            txbUserStudent.ForeColor = Color.FromArgb(129, 60, 125);
            txbUserStudent.Location = new Point(301, 36);
            txbUserStudent.Name = "txbUserStudent";
            txbUserStudent.Size = new Size(122, 23);
            txbUserStudent.TabIndex = 2;
            txbUserStudent.Text = "User name";
            // 
            // txbFNameStudent
            // 
            txbFNameStudent.ForeColor = Color.FromArgb(129, 60, 125);
            txbFNameStudent.Location = new Point(79, 82);
            txbFNameStudent.Name = "txbFNameStudent";
            txbFNameStudent.Size = new Size(122, 23);
            txbFNameStudent.TabIndex = 1;
            txbFNameStudent.Text = "First name";
            // 
            // txbIdStudent
            // 
            txbIdStudent.ForeColor = Color.FromArgb(129, 60, 125);
            txbIdStudent.Location = new Point(79, 36);
            txbIdStudent.Name = "txbIdStudent";
            txbIdStudent.Size = new Size(122, 23);
            txbIdStudent.TabIndex = 0;
            txbIdStudent.Text = "Id";
            // 
            // tabTA
            // 
            tabTA.BackColor = Color.FromArgb(153, 153, 153);
            tabTA.Controls.Add(checkedListCoursesTA);
            tabTA.Controls.Add(lblTeachingTA);
            tabTA.Controls.Add(lblTrackTA);
            tabTA.Controls.Add(lblBirthTA);
            tabTA.Controls.Add(linkBackFromTA);
            tabTA.Controls.Add(btnSignUpTA);
            tabTA.Controls.Add(btnChooseImageTA);
            tabTA.Controls.Add(picTA);
            tabTA.Controls.Add(cmbTrackTA);
            tabTA.Controls.Add(dtpBirthTA);
            tabTA.Controls.Add(txbEmailTA);
            tabTA.Controls.Add(txbLNameTA);
            tabTA.Controls.Add(txbPhoneTA);
            tabTA.Controls.Add(txbFNameTA);
            tabTA.Controls.Add(txbUserTA);
            tabTA.Controls.Add(txbIdTA);
            tabTA.Controls.Add(txbPassTA);
            tabTA.Location = new Point(4, 24);
            tabTA.Name = "tabTA";
            tabTA.Padding = new Padding(3);
            tabTA.Size = new Size(730, 363);
            tabTA.TabIndex = 1;
            tabTA.Text = "TA";
            // 
            // checkedListCoursesTA
            // 
            checkedListCoursesTA.FormattingEnabled = true;
            checkedListCoursesTA.Location = new Point(517, 125);
            checkedListCoursesTA.Name = "checkedListCoursesTA";
            checkedListCoursesTA.Size = new Size(156, 130);
            checkedListCoursesTA.TabIndex = 17;
            // 
            // lblTeachingTA
            // 
            lblTeachingTA.AutoSize = true;
            lblTeachingTA.ForeColor = Color.FromArgb(129, 60, 125);
            lblTeachingTA.Location = new Point(517, 107);
            lblTeachingTA.Name = "lblTeachingTA";
            lblTeachingTA.Size = new Size(156, 15);
            lblTeachingTA.TabIndex = 16;
            lblTeachingTA.Text = "Select the courses you teach";
            // 
            // lblTrackTA
            // 
            lblTrackTA.AutoSize = true;
            lblTrackTA.ForeColor = Color.FromArgb(129, 60, 125);
            lblTrackTA.Location = new Point(542, 34);
            lblTrackTA.Name = "lblTrackTA";
            lblTrackTA.Size = new Size(103, 15);
            lblTrackTA.TabIndex = 15;
            lblTrackTA.Text = "Choose your track";
            // 
            // lblBirthTA
            // 
            lblBirthTA.AutoSize = true;
            lblBirthTA.ForeColor = Color.FromArgb(129, 60, 125);
            lblBirthTA.Location = new Point(106, 306);
            lblBirthTA.Name = "lblBirthTA";
            lblBirthTA.Size = new Size(59, 15);
            lblBirthTA.TabIndex = 14;
            lblBirthTA.Text = "Date birth";
            // 
            // linkBackFromTA
            // 
            linkBackFromTA.AutoSize = true;
            linkBackFromTA.LinkColor = Color.FromArgb(129, 60, 125);
            linkBackFromTA.Location = new Point(13, 3);
            linkBackFromTA.Name = "linkBackFromTA";
            linkBackFromTA.Size = new Size(76, 15);
            linkBackFromTA.TabIndex = 13;
            linkBackFromTA.TabStop = true;
            linkBackFromTA.Text = "Back to login";
            linkBackFromTA.LinkClicked += linkBackFromTA_LinkClicked;
            // 
            // btnSignUpTA
            // 
            btnSignUpTA.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSignUpTA.ForeColor = Color.FromArgb(129, 60, 125);
            btnSignUpTA.Location = new Point(548, 279);
            btnSignUpTA.Name = "btnSignUpTA";
            btnSignUpTA.Size = new Size(97, 42);
            btnSignUpTA.TabIndex = 12;
            btnSignUpTA.Text = "Sign up";
            btnSignUpTA.UseVisualStyleBackColor = true;
            btnSignUpTA.Click += btnSignUpTA_Click;
            // 
            // btnChooseImageTA
            // 
            btnChooseImageTA.ForeColor = Color.FromArgb(129, 60, 125);
            btnChooseImageTA.Location = new Point(286, 137);
            btnChooseImageTA.Name = "btnChooseImageTA";
            btnChooseImageTA.Size = new Size(151, 23);
            btnChooseImageTA.TabIndex = 11;
            btnChooseImageTA.Text = "Choose a profile picture";
            btnChooseImageTA.UseVisualStyleBackColor = true;
            btnChooseImageTA.Click += btnChooseImageTA_Click;
            // 
            // picTA
            // 
            picTA.BorderStyle = BorderStyle.FixedSingle;
            picTA.Location = new Point(286, 185);
            picTA.Name = "picTA";
            picTA.Size = new Size(151, 140);
            picTA.TabIndex = 10;
            picTA.TabStop = false;
            // 
            // cmbTrackTA
            // 
            cmbTrackTA.FormattingEnabled = true;
            cmbTrackTA.Location = new Point(537, 52);
            cmbTrackTA.Name = "cmbTrackTA";
            cmbTrackTA.Size = new Size(121, 23);
            cmbTrackTA.TabIndex = 8;
            cmbTrackTA.SelectedIndexChanged += cmbTrackTA_SelectedIndexChanged;
            // 
            // dtpBirthTA
            // 
            dtpBirthTA.Location = new Point(49, 324);
            dtpBirthTA.Name = "dtpBirthTA";
            dtpBirthTA.Size = new Size(200, 23);
            dtpBirthTA.TabIndex = 7;
            // 
            // txbEmailTA
            // 
            txbEmailTA.ForeColor = Color.FromArgb(129, 60, 125);
            txbEmailTA.Location = new Point(79, 259);
            txbEmailTA.Name = "txbEmailTA";
            txbEmailTA.Size = new Size(122, 23);
            txbEmailTA.TabIndex = 6;
            txbEmailTA.Text = "Email";
            // 
            // txbLNameTA
            // 
            txbLNameTA.ForeColor = Color.FromArgb(129, 60, 125);
            txbLNameTA.Location = new Point(79, 138);
            txbLNameTA.Name = "txbLNameTA";
            txbLNameTA.Size = new Size(122, 23);
            txbLNameTA.TabIndex = 5;
            txbLNameTA.Text = "Last name";
            // 
            // txbPhoneTA
            // 
            txbPhoneTA.ForeColor = Color.FromArgb(129, 60, 125);
            txbPhoneTA.Location = new Point(79, 197);
            txbPhoneTA.Name = "txbPhoneTA";
            txbPhoneTA.Size = new Size(122, 23);
            txbPhoneTA.TabIndex = 4;
            txbPhoneTA.Text = "Phone number";
            // 
            // txbFNameTA
            // 
            txbFNameTA.ForeColor = Color.FromArgb(129, 60, 125);
            txbFNameTA.Location = new Point(79, 84);
            txbFNameTA.Name = "txbFNameTA";
            txbFNameTA.Size = new Size(122, 23);
            txbFNameTA.TabIndex = 3;
            txbFNameTA.Text = "First name";
            // 
            // txbUserTA
            // 
            txbUserTA.ForeColor = Color.FromArgb(129, 60, 125);
            txbUserTA.Location = new Point(300, 34);
            txbUserTA.Name = "txbUserTA";
            txbUserTA.Size = new Size(122, 23);
            txbUserTA.TabIndex = 2;
            txbUserTA.Text = "User name";
            // 
            // txbIdTA
            // 
            txbIdTA.ForeColor = Color.FromArgb(129, 60, 125);
            txbIdTA.Location = new Point(79, 34);
            txbIdTA.Name = "txbIdTA";
            txbIdTA.Size = new Size(122, 23);
            txbIdTA.TabIndex = 1;
            txbIdTA.Text = "Id";
            // 
            // txbPassTA
            // 
            txbPassTA.ForeColor = Color.FromArgb(129, 60, 125);
            txbPassTA.Location = new Point(301, 82);
            txbPassTA.Name = "txbPassTA";
            txbPassTA.Size = new Size(122, 23);
            txbPassTA.TabIndex = 0;
            txbPassTA.Text = "Password";
            // 
            // tabLecturer
            // 
            tabLecturer.BackColor = Color.FromArgb(153, 153, 153);
            tabLecturer.Controls.Add(checkedListCoursesLecturer);
            tabLecturer.Controls.Add(lblExpertiseLecturer);
            tabLecturer.Controls.Add(cmbExpertiseLecturer);
            tabLecturer.Controls.Add(lblTeachingLecturer);
            tabLecturer.Controls.Add(lblBirthLecturer);
            tabLecturer.Controls.Add(linkBackFromLecturer);
            tabLecturer.Controls.Add(btnSignUpLecturer);
            tabLecturer.Controls.Add(btnChooseImageLecturer);
            tabLecturer.Controls.Add(picLecturer);
            tabLecturer.Controls.Add(dtpBirthLecturer);
            tabLecturer.Controls.Add(txbUserLecturer);
            tabLecturer.Controls.Add(txbEmailLecturer);
            tabLecturer.Controls.Add(txbIdLecturer);
            tabLecturer.Controls.Add(txbLNameLecturer);
            tabLecturer.Controls.Add(txbPhoneLecturer);
            tabLecturer.Controls.Add(txbFNameLecturer);
            tabLecturer.Controls.Add(txbPassLecturer);
            tabLecturer.Location = new Point(4, 24);
            tabLecturer.Name = "tabLecturer";
            tabLecturer.Padding = new Padding(3);
            tabLecturer.Size = new Size(730, 363);
            tabLecturer.TabIndex = 2;
            tabLecturer.Text = "Lecturer";
            // 
            // checkedListCoursesLecturer
            // 
            checkedListCoursesLecturer.FormattingEnabled = true;
            checkedListCoursesLecturer.Location = new Point(505, 125);
            checkedListCoursesLecturer.Name = "checkedListCoursesLecturer";
            checkedListCoursesLecturer.Size = new Size(156, 130);
            checkedListCoursesLecturer.TabIndex = 18;
            // 
            // lblExpertiseLecturer
            // 
            lblExpertiseLecturer.AutoSize = true;
            lblExpertiseLecturer.ForeColor = Color.FromArgb(129, 60, 125);
            lblExpertiseLecturer.Location = new Point(526, 33);
            lblExpertiseLecturer.Name = "lblExpertiseLecturer";
            lblExpertiseLecturer.Size = new Size(123, 15);
            lblExpertiseLecturer.TabIndex = 17;
            lblExpertiseLecturer.Text = "Choose your expertise";
            // 
            // cmbExpertiseLecturer
            // 
            cmbExpertiseLecturer.FormattingEnabled = true;
            cmbExpertiseLecturer.Location = new Point(526, 52);
            cmbExpertiseLecturer.Name = "cmbExpertiseLecturer";
            cmbExpertiseLecturer.Size = new Size(121, 23);
            cmbExpertiseLecturer.TabIndex = 16;
            cmbExpertiseLecturer.SelectedIndexChanged += cmbExpertiseLecturer_SelectedIndexChanged;
            // 
            // lblTeachingLecturer
            // 
            lblTeachingLecturer.AutoSize = true;
            lblTeachingLecturer.ForeColor = Color.FromArgb(129, 60, 125);
            lblTeachingLecturer.Location = new Point(505, 107);
            lblTeachingLecturer.Name = "lblTeachingLecturer";
            lblTeachingLecturer.Size = new Size(156, 15);
            lblTeachingLecturer.TabIndex = 15;
            lblTeachingLecturer.Text = "Select the courses you teach";
            // 
            // lblBirthLecturer
            // 
            lblBirthLecturer.AutoSize = true;
            lblBirthLecturer.ForeColor = Color.FromArgb(129, 60, 125);
            lblBirthLecturer.Location = new Point(105, 306);
            lblBirthLecturer.Name = "lblBirthLecturer";
            lblBirthLecturer.Size = new Size(59, 15);
            lblBirthLecturer.TabIndex = 14;
            lblBirthLecturer.Text = "Date birth";
            // 
            // linkBackFromLecturer
            // 
            linkBackFromLecturer.AutoSize = true;
            linkBackFromLecturer.LinkColor = Color.FromArgb(129, 60, 125);
            linkBackFromLecturer.Location = new Point(13, 3);
            linkBackFromLecturer.Name = "linkBackFromLecturer";
            linkBackFromLecturer.Size = new Size(76, 15);
            linkBackFromLecturer.TabIndex = 13;
            linkBackFromLecturer.TabStop = true;
            linkBackFromLecturer.Text = "Back to login";
            linkBackFromLecturer.LinkClicked += linkBackFromLecturer_LinkClicked;
            // 
            // btnSignUpLecturer
            // 
            btnSignUpLecturer.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSignUpLecturer.ForeColor = Color.FromArgb(129, 60, 125);
            btnSignUpLecturer.Location = new Point(535, 279);
            btnSignUpLecturer.Name = "btnSignUpLecturer";
            btnSignUpLecturer.Size = new Size(97, 42);
            btnSignUpLecturer.TabIndex = 12;
            btnSignUpLecturer.Text = "Sigh up";
            btnSignUpLecturer.UseVisualStyleBackColor = true;
            btnSignUpLecturer.Click += btnSignUpLecturer_Click;
            // 
            // btnChooseImageLecturer
            // 
            btnChooseImageLecturer.ForeColor = Color.FromArgb(129, 60, 125);
            btnChooseImageLecturer.Location = new Point(284, 136);
            btnChooseImageLecturer.Name = "btnChooseImageLecturer";
            btnChooseImageLecturer.Size = new Size(151, 23);
            btnChooseImageLecturer.TabIndex = 11;
            btnChooseImageLecturer.Text = "Choose a profile picture";
            btnChooseImageLecturer.UseVisualStyleBackColor = true;
            btnChooseImageLecturer.Click += btnChooseImageLecturer_Click;
            // 
            // picLecturer
            // 
            picLecturer.BorderStyle = BorderStyle.FixedSingle;
            picLecturer.Location = new Point(284, 185);
            picLecturer.Name = "picLecturer";
            picLecturer.Size = new Size(151, 140);
            picLecturer.TabIndex = 10;
            picLecturer.TabStop = false;
            // 
            // dtpBirthLecturer
            // 
            dtpBirthLecturer.Location = new Point(43, 324);
            dtpBirthLecturer.Name = "dtpBirthLecturer";
            dtpBirthLecturer.Size = new Size(200, 23);
            dtpBirthLecturer.TabIndex = 8;
            // 
            // txbUserLecturer
            // 
            txbUserLecturer.ForeColor = Color.FromArgb(129, 60, 125);
            txbUserLecturer.Location = new Point(300, 33);
            txbUserLecturer.Name = "txbUserLecturer";
            txbUserLecturer.Size = new Size(122, 23);
            txbUserLecturer.TabIndex = 7;
            txbUserLecturer.Text = "User name";
            // 
            // txbEmailLecturer
            // 
            txbEmailLecturer.ForeColor = Color.FromArgb(129, 60, 125);
            txbEmailLecturer.Location = new Point(79, 259);
            txbEmailLecturer.Name = "txbEmailLecturer";
            txbEmailLecturer.Size = new Size(122, 23);
            txbEmailLecturer.TabIndex = 6;
            txbEmailLecturer.Text = "Email";
            // 
            // txbIdLecturer
            // 
            txbIdLecturer.ForeColor = Color.FromArgb(129, 60, 125);
            txbIdLecturer.Location = new Point(79, 33);
            txbIdLecturer.Name = "txbIdLecturer";
            txbIdLecturer.Size = new Size(122, 23);
            txbIdLecturer.TabIndex = 5;
            txbIdLecturer.Text = "Id";
            // 
            // txbLNameLecturer
            // 
            txbLNameLecturer.ForeColor = Color.FromArgb(129, 60, 125);
            txbLNameLecturer.Location = new Point(79, 137);
            txbLNameLecturer.Name = "txbLNameLecturer";
            txbLNameLecturer.Size = new Size(122, 23);
            txbLNameLecturer.TabIndex = 4;
            txbLNameLecturer.Text = "Last name";
            // 
            // txbPhoneLecturer
            // 
            txbPhoneLecturer.ForeColor = Color.FromArgb(129, 60, 125);
            txbPhoneLecturer.Location = new Point(79, 197);
            txbPhoneLecturer.Name = "txbPhoneLecturer";
            txbPhoneLecturer.Size = new Size(122, 23);
            txbPhoneLecturer.TabIndex = 3;
            txbPhoneLecturer.Text = "Phone number";
            // 
            // txbFNameLecturer
            // 
            txbFNameLecturer.ForeColor = Color.FromArgb(129, 60, 125);
            txbFNameLecturer.Location = new Point(79, 85);
            txbFNameLecturer.Name = "txbFNameLecturer";
            txbFNameLecturer.Size = new Size(122, 23);
            txbFNameLecturer.TabIndex = 2;
            txbFNameLecturer.Text = "First name";
            // 
            // txbPassLecturer
            // 
            txbPassLecturer.ForeColor = Color.FromArgb(129, 60, 125);
            txbPassLecturer.Location = new Point(301, 85);
            txbPassLecturer.Name = "txbPassLecturer";
            txbPassLecturer.Size = new Size(121, 23);
            txbPassLecturer.TabIndex = 0;
            txbPassLecturer.Text = "Password";
            // 
            // tabHead
            // 
            tabHead.BackColor = Color.FromArgb(153, 153, 153);
            tabHead.Controls.Add(lblTeachingCoursesHead);
            tabHead.Controls.Add(checkListCoursesHead);
            tabHead.Controls.Add(cmbExpertiseHead);
            tabHead.Controls.Add(lblExpertiseHead);
            tabHead.Controls.Add(lblBirthHead);
            tabHead.Controls.Add(linkBackFromHead);
            tabHead.Controls.Add(picHead);
            tabHead.Controls.Add(btnChooseImageHead);
            tabHead.Controls.Add(btnSignUpHead);
            tabHead.Controls.Add(dtpBirthHead);
            tabHead.Controls.Add(txbFNameHead);
            tabHead.Controls.Add(txbUserHead);
            tabHead.Controls.Add(txbPassHead);
            tabHead.Controls.Add(txbEmailHead);
            tabHead.Controls.Add(txbPhoneHead);
            tabHead.Controls.Add(txbLNameHead);
            tabHead.Controls.Add(txbIdHead);
            tabHead.Location = new Point(4, 24);
            tabHead.Name = "tabHead";
            tabHead.Padding = new Padding(3);
            tabHead.Size = new Size(730, 363);
            tabHead.TabIndex = 3;
            tabHead.Text = "Head Of Department";
            // 
            // lblTeachingCoursesHead
            // 
            lblTeachingCoursesHead.AutoSize = true;
            lblTeachingCoursesHead.ForeColor = Color.FromArgb(129, 60, 125);
            lblTeachingCoursesHead.Location = new Point(495, 107);
            lblTeachingCoursesHead.Name = "lblTeachingCoursesHead";
            lblTeachingCoursesHead.Size = new Size(156, 15);
            lblTeachingCoursesHead.TabIndex = 18;
            lblTeachingCoursesHead.Text = "Select the courses you teach";
            // 
            // checkListCoursesHead
            // 
            checkListCoursesHead.FormattingEnabled = true;
            checkListCoursesHead.Location = new Point(495, 125);
            checkListCoursesHead.Name = "checkListCoursesHead";
            checkListCoursesHead.Size = new Size(156, 130);
            checkListCoursesHead.TabIndex = 17;
            // 
            // cmbExpertiseHead
            // 
            cmbExpertiseHead.FormattingEnabled = true;
            cmbExpertiseHead.Location = new Point(513, 57);
            cmbExpertiseHead.Name = "cmbExpertiseHead";
            cmbExpertiseHead.Size = new Size(121, 23);
            cmbExpertiseHead.TabIndex = 16;
            cmbExpertiseHead.SelectedIndexChanged += cmbExpertiseHead_SelectedIndexChanged;
            // 
            // lblExpertiseHead
            // 
            lblExpertiseHead.AutoSize = true;
            lblExpertiseHead.ForeColor = Color.FromArgb(129, 60, 125);
            lblExpertiseHead.Location = new Point(511, 34);
            lblExpertiseHead.Name = "lblExpertiseHead";
            lblExpertiseHead.Size = new Size(123, 15);
            lblExpertiseHead.TabIndex = 15;
            lblExpertiseHead.Text = "Choose your expertise";
            // 
            // lblBirthHead
            // 
            lblBirthHead.AutoSize = true;
            lblBirthHead.ForeColor = Color.FromArgb(129, 60, 125);
            lblBirthHead.Location = new Point(112, 306);
            lblBirthHead.Name = "lblBirthHead";
            lblBirthHead.Size = new Size(59, 15);
            lblBirthHead.TabIndex = 14;
            lblBirthHead.Text = "Date birth";
            // 
            // linkBackFromHead
            // 
            linkBackFromHead.AutoSize = true;
            linkBackFromHead.LinkColor = Color.FromArgb(129, 60, 125);
            linkBackFromHead.Location = new Point(17, 3);
            linkBackFromHead.Name = "linkBackFromHead";
            linkBackFromHead.Size = new Size(76, 15);
            linkBackFromHead.TabIndex = 12;
            linkBackFromHead.TabStop = true;
            linkBackFromHead.Text = "Back to login";
            linkBackFromHead.LinkClicked += linkBackFromHead_LinkClicked;
            // 
            // picHead
            // 
            picHead.BorderStyle = BorderStyle.FixedSingle;
            picHead.Location = new Point(284, 181);
            picHead.Name = "picHead";
            picHead.Size = new Size(151, 140);
            picHead.TabIndex = 11;
            picHead.TabStop = false;
            // 
            // btnChooseImageHead
            // 
            btnChooseImageHead.ForeColor = Color.FromArgb(129, 60, 125);
            btnChooseImageHead.Location = new Point(284, 139);
            btnChooseImageHead.Name = "btnChooseImageHead";
            btnChooseImageHead.Size = new Size(151, 23);
            btnChooseImageHead.TabIndex = 9;
            btnChooseImageHead.Text = "Choose a profile picture";
            btnChooseImageHead.UseVisualStyleBackColor = true;
            btnChooseImageHead.Click += btnChooseImageHead_Click;
            // 
            // btnSignUpHead
            // 
            btnSignUpHead.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSignUpHead.ForeColor = Color.FromArgb(129, 60, 125);
            btnSignUpHead.Location = new Point(526, 280);
            btnSignUpHead.Name = "btnSignUpHead";
            btnSignUpHead.Size = new Size(97, 42);
            btnSignUpHead.TabIndex = 8;
            btnSignUpHead.Text = "Sign up";
            btnSignUpHead.UseVisualStyleBackColor = true;
            btnSignUpHead.Click += btnSignUpHead_Click;
            // 
            // dtpBirthHead
            // 
            dtpBirthHead.Location = new Point(45, 324);
            dtpBirthHead.Name = "dtpBirthHead";
            dtpBirthHead.Size = new Size(200, 23);
            dtpBirthHead.TabIndex = 7;
            // 
            // txbFNameHead
            // 
            txbFNameHead.ForeColor = Color.FromArgb(129, 60, 125);
            txbFNameHead.Location = new Point(79, 86);
            txbFNameHead.Name = "txbFNameHead";
            txbFNameHead.Size = new Size(122, 23);
            txbFNameHead.TabIndex = 6;
            txbFNameHead.Text = "First name";
            // 
            // txbUserHead
            // 
            txbUserHead.ForeColor = Color.FromArgb(129, 60, 125);
            txbUserHead.Location = new Point(300, 34);
            txbUserHead.Name = "txbUserHead";
            txbUserHead.Size = new Size(122, 23);
            txbUserHead.TabIndex = 5;
            txbUserHead.Text = "User name";
            // 
            // txbPassHead
            // 
            txbPassHead.ForeColor = Color.FromArgb(129, 60, 125);
            txbPassHead.Location = new Point(301, 86);
            txbPassHead.Name = "txbPassHead";
            txbPassHead.Size = new Size(122, 23);
            txbPassHead.TabIndex = 4;
            txbPassHead.Text = "Password";
            // 
            // txbEmailHead
            // 
            txbEmailHead.ForeColor = Color.FromArgb(129, 60, 125);
            txbEmailHead.Location = new Point(79, 259);
            txbEmailHead.Name = "txbEmailHead";
            txbEmailHead.Size = new Size(122, 23);
            txbEmailHead.TabIndex = 3;
            txbEmailHead.Text = "Email";
            // 
            // txbPhoneHead
            // 
            txbPhoneHead.ForeColor = Color.FromArgb(129, 60, 125);
            txbPhoneHead.Location = new Point(79, 197);
            txbPhoneHead.Name = "txbPhoneHead";
            txbPhoneHead.Size = new Size(122, 23);
            txbPhoneHead.TabIndex = 2;
            txbPhoneHead.Text = "Phone number";
            // 
            // txbLNameHead
            // 
            txbLNameHead.ForeColor = Color.FromArgb(129, 60, 125);
            txbLNameHead.Location = new Point(79, 140);
            txbLNameHead.Name = "txbLNameHead";
            txbLNameHead.Size = new Size(122, 23);
            txbLNameHead.TabIndex = 1;
            txbLNameHead.Text = "Last name";
            // 
            // txbIdHead
            // 
            txbIdHead.ForeColor = Color.FromArgb(129, 60, 125);
            txbIdHead.Location = new Point(79, 34);
            txbIdHead.Name = "txbIdHead";
            txbIdHead.Size = new Size(122, 23);
            txbIdHead.TabIndex = 0;
            txbIdHead.Text = "Id";
            // 
            // logAndRegForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlReg);
            Controls.Add(pnlLogin);
            Name = "logAndRegForm";
            Text = "Form1";
            FormClosing += LogAndRegForm_FormClosing;
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            pnlReg.ResumeLayout(false);
            checkedListCoursesHead.ResumeLayout(false);
            tabStudent.ResumeLayout(false);
            tabStudent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picStudent).EndInit();
            tabTA.ResumeLayout(false);
            tabTA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTA).EndInit();
            tabLecturer.ResumeLayout(false);
            tabLecturer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLecturer).EndInit();
            tabHead.ResumeLayout(false);
            tabHead.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picHead).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLogin;
        private Label lbLogUser;
        private Label lbLogin;
        private Label label3;
        private TextBox txbLogUser;
        private Label lbLogPass;
        private TextBox logPassword;
        private Button btnLog;
        private LinkLabel linkGoReg;
        private LinkLabel linkLabel1;
        private Panel pnlReg;
        private TabControl checkedListCoursesHead;
        private TabPage tabStudent;
        private Button btnSignUpStudent;
        private Button btnChooseImageStudent;
        private PictureBox picStudent;
        private Label lblTrackStudent;
        private ComboBox cmbTrackStudent;
        private Label label1;
        private DateTimePicker dtpBirthStudent;
        private TextBox txbPhoneStudent;
        private TextBox txbEmailStudent;
        private TextBox txbPassStudent;
        private TextBox txbLNameStudent;
        private TextBox txbUserStudent;
        private TextBox txbFNameStudent;
        private TextBox txbIdStudent;
        private TabPage tabTA;
        private TabPage tabLecturer;
        private TabPage tabHead;
        private LinkLabel linkBackFromStudent;
        private TextBox txbEmailTA;
        private TextBox txbLNameTA;
        private TextBox txbPhoneTA;
        private TextBox txbFNameTA;
        private TextBox txbUserTA;
        private TextBox txbIdTA;
        private TextBox txbPassTA;
        private PictureBox picTA;
        private ComboBox cmbTrackTA;
        private DateTimePicker dtpBirthTA;
        private LinkLabel linkBackFromTA;
        private Button btnSignUpTA;
        private Button btnChooseImageTA;
        private Label lblTeachingTA;
        private Label lblTrackTA;
        private Label lblBirthTA;
        private TextBox txbUserLecturer;
        private TextBox txbEmailLecturer;
        private TextBox txbIdLecturer;
        private TextBox txbLNameLecturer;
        private TextBox txbPhoneLecturer;
        private TextBox txbFNameLecturer;
        private TextBox txbPassLecturer;
        private PictureBox picLecturer;
        private DateTimePicker dtpBirthLecturer;
        private Label lblTeachingLecturer;
        private Label lblBirthLecturer;
        private LinkLabel linkBackFromLecturer;
        private Button btnSignUpLecturer;
        private Button btnChooseImageLecturer;
        private TextBox txbIdHead;
        private TextBox txbUserHead;
        private TextBox txbPassHead;
        private TextBox txbEmailHead;
        private TextBox txbPhoneHead;
        private TextBox txbLNameHead;
        private Button btnChooseImageHead;
        private Button btnSignUpHead;
        private DateTimePicker dtpBirthHead;
        private TextBox txbFNameHead;
        private PictureBox picHead;
        private Label lblBirthHead;
        private LinkLabel linkBackFromHead;
        private Label lblExpertiseLecturer;
        private ComboBox cmbExpertiseLecturer;
        private ComboBox cmbExpertiseHead;
        private Label lblExpertiseHead;
        private CheckedListBox checkedListCoursesTA;
        private CheckedListBox checkedListCoursesLecturer;
        private CheckedListBox checkListCoursesHead;
        private Label lblTeachingCoursesHead;
    }
}
