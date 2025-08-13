
namespace finalProject
{
    partial class Form1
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            panel1 = new Panel();
            label4 = new Label();
            MessageStar = new ListBox();
            coursesListBox = new ListBox();
            NameStudent = new TextBox();
            List1 = new Label();
            Namestudent2 = new TextBox();
            Lastname = new Label();
            Editbutton = new Button();
            label1 = new Label();
            PictureNew = new Button();
            txtCredits = new Label();
            studentPicture = new PictureBox();
            creditStudent = new TextBox();
            FirstName = new Label();
            gmailStudent = new TextBox();
            IdStudent = new TextBox();
            gmail = new Label();
            ageStudent = new TextBox();
            age = new Label();
            Id = new Label();
            tabPage2 = new TabPage();
            panel2 = new Panel();
            SortBySenderTypeButton = new Button();
            SortByFavoriteButton = new Button();
            SortByDateButton = new Button();
            EditFavoritesButton = new Button();
            FavoriteSelector = new CheckedListBox();
            MessageRegular = new ListBox();
            StudentMessage = new Label();
            tabPage3 = new TabPage();
            panel3 = new Panel();
            SendMessageButton = new Button();
            label3 = new Label();
            comboBoxSearchType = new ComboBox();
            SearchResults = new ListBox();
            SearchButton = new Button();
            SearchBox = new TextBox();
            tabPage4 = new TabPage();
            panel4 = new Panel();
            label2 = new Label();
            colorPickerButton = new Button();
            textSizeTrackBar = new TrackBar();
            darkModeCheckBox = new CheckBox();
            colorDialog1 = new ColorDialog();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)studentPicture).BeginInit();
            tabPage2.SuspendLayout();
            panel2.SuspendLayout();
            tabPage3.SuspendLayout();
            panel3.SuspendLayout();
            tabPage4.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)textSizeTrackBar).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Location = new Point(5, 4);
            tabControl1.Margin = new Padding(1);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(978, 324);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(panel1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Margin = new Padding(1);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(1);
            tabPage1.Size = new Size(970, 296);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Personal Info";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(MessageStar);
            panel1.Controls.Add(coursesListBox);
            panel1.Controls.Add(NameStudent);
            panel1.Controls.Add(List1);
            panel1.Controls.Add(Namestudent2);
            panel1.Controls.Add(Lastname);
            panel1.Controls.Add(Editbutton);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(PictureNew);
            panel1.Controls.Add(txtCredits);
            panel1.Controls.Add(studentPicture);
            panel1.Controls.Add(creditStudent);
            panel1.Controls.Add(FirstName);
            panel1.Controls.Add(gmailStudent);
            panel1.Controls.Add(IdStudent);
            panel1.Controls.Add(gmail);
            panel1.Controls.Add(ageStudent);
            panel1.Controls.Add(age);
            panel1.Controls.Add(Id);
            panel1.Location = new Point(2, 7);
            panel1.Margin = new Padding(1);
            panel1.Name = "panel1";
            panel1.Size = new Size(960, 288);
            panel1.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(187, 169);
            label4.Margin = new Padding(1, 0, 1, 0);
            label4.Name = "label4";
            label4.Size = new Size(69, 15);
            label4.TabIndex = 39;
            label4.Text = "Courses list";
            // 
            // MessageStar
            // 
            MessageStar.BackColor = SystemColors.InactiveCaption;
            MessageStar.FormattingEnabled = true;
            MessageStar.ItemHeight = 15;
            MessageStar.Location = new Point(15, 30);
            MessageStar.Margin = new Padding(1);
            MessageStar.Name = "MessageStar";
            MessageStar.Size = new Size(485, 124);
            MessageStar.TabIndex = 28;
            // 
            // coursesListBox
            // 
            coursesListBox.BackColor = SystemColors.Menu;
            coursesListBox.FormattingEnabled = true;
            coursesListBox.ItemHeight = 15;
            coursesListBox.Location = new Point(107, 185);
            coursesListBox.Margin = new Padding(1);
            coursesListBox.Name = "coursesListBox";
            coursesListBox.Size = new Size(227, 94);
            coursesListBox.TabIndex = 38;
            // 
            // NameStudent
            // 
            NameStudent.BackColor = SystemColors.Control;
            NameStudent.Location = new Point(620, 64);
            NameStudent.Margin = new Padding(1);
            NameStudent.Name = "NameStudent";
            NameStudent.Size = new Size(105, 23);
            NameStudent.TabIndex = 37;
            // 
            // List1
            // 
            List1.AutoSize = true;
            List1.BackColor = Color.Transparent;
            List1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            List1.Location = new Point(157, 5);
            List1.Margin = new Padding(1, 0, 1, 0);
            List1.Name = "List1";
            List1.Size = new Size(105, 45);
            List1.TabIndex = 36;
            List1.Text = "Starred Messages\n\n:";
            // 
            // Namestudent2
            // 
            Namestudent2.Location = new Point(620, 97);
            Namestudent2.Margin = new Padding(1);
            Namestudent2.Name = "Namestudent2";
            Namestudent2.ReadOnly = true;
            Namestudent2.Size = new Size(105, 23);
            Namestudent2.TabIndex = 35;
            // 
            // Lastname
            // 
            Lastname.AutoSize = true;
            Lastname.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lastname.Location = new Point(736, 97);
            Lastname.Margin = new Padding(1, 0, 1, 0);
            Lastname.Name = "Lastname";
            Lastname.Size = new Size(66, 15);
            Lastname.TabIndex = 34;
            Lastname.Text = ":Last name";
            // 
            // Editbutton
            // 
            Editbutton.Location = new Point(859, 130);
            Editbutton.Margin = new Padding(1);
            Editbutton.Name = "Editbutton";
            Editbutton.Size = new Size(77, 21);
            Editbutton.TabIndex = 33;
            Editbutton.Text = "Edit Details";
            Editbutton.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 20.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(590, 14);
            label1.Margin = new Padding(1, 0, 1, 0);
            label1.Name = "label1";
            label1.Size = new Size(239, 33);
            label1.TabIndex = 32;
            label1.Text = "Personal info:";
            // 
            // PictureNew
            // 
            PictureNew.Location = new Point(843, 103);
            PictureNew.Margin = new Padding(1);
            PictureNew.Name = "PictureNew";
            PictureNew.Size = new Size(103, 20);
            PictureNew.TabIndex = 31;
            PictureNew.Text = "Change Picture";
            PictureNew.UseVisualStyleBackColor = true;
            // 
            // txtCredits
            // 
            txtCredits.AutoSize = true;
            txtCredits.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtCredits.Location = new Point(649, 233);
            txtCredits.Margin = new Padding(1, 0, 1, 0);
            txtCredits.Name = "txtCredits";
            txtCredits.Size = new Size(49, 15);
            txtCredits.TabIndex = 30;
            txtCredits.Text = ":Credits";
            // 
            // studentPicture
            // 
            studentPicture.BorderStyle = BorderStyle.Fixed3D;
            studentPicture.Location = new Point(841, 14);
            studentPicture.Margin = new Padding(1);
            studentPicture.Name = "studentPicture";
            studentPicture.Size = new Size(107, 76);
            studentPicture.SizeMode = PictureBoxSizeMode.Zoom;
            studentPicture.TabIndex = 20;
            studentPicture.TabStop = false;
            // 
            // creditStudent
            // 
            creditStudent.Location = new Point(622, 255);
            creditStudent.Margin = new Padding(1);
            creditStudent.Name = "creditStudent";
            creditStudent.ReadOnly = true;
            creditStudent.Size = new Size(105, 23);
            creditStudent.TabIndex = 29;
            // 
            // FirstName
            // 
            FirstName.AutoSize = true;
            FirstName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            FirstName.ForeColor = SystemColors.ActiveCaptionText;
            FirstName.Location = new Point(736, 66);
            FirstName.Margin = new Padding(1, 0, 1, 0);
            FirstName.Name = "FirstName";
            FirstName.Size = new Size(70, 15);
            FirstName.TabIndex = 21;
            FirstName.Text = ":First Name";
            // 
            // gmailStudent
            // 
            gmailStudent.Location = new Point(502, 201);
            gmailStudent.Margin = new Padding(1);
            gmailStudent.Name = "gmailStudent";
            gmailStudent.ReadOnly = true;
            gmailStudent.Size = new Size(265, 23);
            gmailStudent.TabIndex = 27;
            // 
            // IdStudent
            // 
            IdStudent.Location = new Point(609, 167);
            IdStudent.Margin = new Padding(1);
            IdStudent.Name = "IdStudent";
            IdStudent.ReadOnly = true;
            IdStudent.Size = new Size(146, 23);
            IdStudent.TabIndex = 22;
            // 
            // gmail
            // 
            gmail.AutoSize = true;
            gmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gmail.Location = new Point(776, 201);
            gmail.Margin = new Padding(1, 0, 1, 0);
            gmail.Name = "gmail";
            gmail.Size = new Size(42, 15);
            gmail.TabIndex = 26;
            gmail.Text = ":Gmail";
            // 
            // ageStudent
            // 
            ageStudent.Location = new Point(693, 133);
            ageStudent.Margin = new Padding(1);
            ageStudent.Name = "ageStudent";
            ageStudent.ReadOnly = true;
            ageStudent.Size = new Size(42, 23);
            ageStudent.TabIndex = 23;
            // 
            // age
            // 
            age.AutoSize = true;
            age.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            age.ForeColor = SystemColors.ActiveCaptionText;
            age.Location = new Point(748, 135);
            age.Margin = new Padding(1, 0, 1, 0);
            age.Name = "age";
            age.Size = new Size(32, 15);
            age.TabIndex = 25;
            age.Text = ":Age";
            // 
            // Id
            // 
            Id.AutoSize = true;
            Id.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Id.Location = new Point(766, 167);
            Id.Margin = new Padding(1, 0, 1, 0);
            Id.Name = "Id";
            Id.Size = new Size(21, 15);
            Id.TabIndex = 24;
            Id.Text = ":Id";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(panel2);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Margin = new Padding(1);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(1);
            tabPage2.Size = new Size(970, 296);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Messages";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightGray;
            panel2.Controls.Add(SortBySenderTypeButton);
            panel2.Controls.Add(SortByFavoriteButton);
            panel2.Controls.Add(SortByDateButton);
            panel2.Controls.Add(EditFavoritesButton);
            panel2.Controls.Add(FavoriteSelector);
            panel2.Controls.Add(MessageRegular);
            panel2.Controls.Add(StudentMessage);
            panel2.Location = new Point(2, 6);
            panel2.Margin = new Padding(1);
            panel2.Name = "panel2";
            panel2.Size = new Size(965, 284);
            panel2.TabIndex = 0;
            // 
            // SortBySenderTypeButton
            // 
            SortBySenderTypeButton.Location = new Point(676, 240);
            SortBySenderTypeButton.Margin = new Padding(1);
            SortBySenderTypeButton.Name = "SortBySenderTypeButton";
            SortBySenderTypeButton.Size = new Size(136, 21);
            SortBySenderTypeButton.TabIndex = 6;
            SortBySenderTypeButton.Text = "Sort By Sender Type";
            SortBySenderTypeButton.UseVisualStyleBackColor = true;
            SortBySenderTypeButton.Click += SortBySenderTypeButton_Click_1;
            // 
            // SortByFavoriteButton
            // 
            SortByFavoriteButton.Location = new Point(510, 240);
            SortByFavoriteButton.Margin = new Padding(1);
            SortByFavoriteButton.Name = "SortByFavoriteButton";
            SortByFavoriteButton.Size = new Size(131, 21);
            SortByFavoriteButton.TabIndex = 5;
            SortByFavoriteButton.Text = "Sort By Favorite";
            SortByFavoriteButton.UseVisualStyleBackColor = true;
            SortByFavoriteButton.Click += SortByFavoriteButton_Click_1;
            // 
            // SortByDateButton
            // 
            SortByDateButton.Location = new Point(359, 240);
            SortByDateButton.Margin = new Padding(1);
            SortByDateButton.Name = "SortByDateButton";
            SortByDateButton.Size = new Size(119, 21);
            SortByDateButton.TabIndex = 4;
            SortByDateButton.Text = "Sort By Date";
            SortByDateButton.UseVisualStyleBackColor = true;
            SortByDateButton.Click += SortByDateButton_Click_1;
            // 
            // EditFavoritesButton
            // 
            EditFavoritesButton.Location = new Point(182, 240);
            EditFavoritesButton.Margin = new Padding(1);
            EditFavoritesButton.Name = "EditFavoritesButton";
            EditFavoritesButton.Size = new Size(128, 21);
            EditFavoritesButton.TabIndex = 3;
            EditFavoritesButton.Text = "Select to change favs";
            EditFavoritesButton.UseVisualStyleBackColor = true;
            EditFavoritesButton.Click += EditFavoritesButton_Click;
            // 
            // FavoriteSelector
            // 
            FavoriteSelector.BackColor = SystemColors.InactiveCaption;
            FavoriteSelector.FormattingEnabled = true;
            FavoriteSelector.Location = new Point(138, 49);
            FavoriteSelector.Margin = new Padding(1);
            FavoriteSelector.Name = "FavoriteSelector";
            FavoriteSelector.Size = new Size(691, 166);
            FavoriteSelector.TabIndex = 2;
            // 
            // MessageRegular
            // 
            MessageRegular.BackColor = SystemColors.InactiveCaption;
            MessageRegular.FormattingEnabled = true;
            MessageRegular.ItemHeight = 15;
            MessageRegular.Location = new Point(138, 46);
            MessageRegular.Margin = new Padding(1);
            MessageRegular.Name = "MessageRegular";
            MessageRegular.Size = new Size(688, 169);
            MessageRegular.TabIndex = 1;
            // 
            // StudentMessage
            // 
            StudentMessage.AutoSize = true;
            StudentMessage.Font = new Font("Showcard Gothic", 20.1F, FontStyle.Bold, GraphicsUnit.Point, 0);
            StudentMessage.Location = new Point(351, 7);
            StudentMessage.Margin = new Padding(1, 0, 1, 0);
            StudentMessage.Name = "StudentMessage";
            StudentMessage.Size = new Size(316, 33);
            StudentMessage.TabIndex = 0;
            StudentMessage.Text = "Student's Messages:";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(panel3);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Margin = new Padding(1);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(1);
            tabPage3.Size = new Size(970, 296);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Find People";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightGray;
            panel3.Controls.Add(SendMessageButton);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(comboBoxSearchType);
            panel3.Controls.Add(SearchResults);
            panel3.Controls.Add(SearchButton);
            panel3.Controls.Add(SearchBox);
            panel3.Location = new Point(2, 9);
            panel3.Margin = new Padding(1);
            panel3.Name = "panel3";
            panel3.Size = new Size(965, 284);
            panel3.TabIndex = 1;
            // 
            // SendMessageButton
            // 
            SendMessageButton.Location = new Point(497, 228);
            SendMessageButton.Margin = new Padding(1);
            SendMessageButton.Name = "SendMessageButton";
            SendMessageButton.Size = new Size(361, 21);
            SendMessageButton.TabIndex = 5;
            SendMessageButton.Text = "Send message";
            SendMessageButton.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Showcard Gothic", 21.9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(366, 4);
            label3.Margin = new Padding(1, 0, 1, 0);
            label3.Name = "label3";
            label3.Size = new Size(247, 37);
            label3.TabIndex = 4;
            label3.Text = "Search People";
            // 
            // comboBoxSearchType
            // 
            comboBoxSearchType.BackColor = SystemColors.ActiveCaption;
            comboBoxSearchType.FormattingEnabled = true;
            comboBoxSearchType.Location = new Point(79, 57);
            comboBoxSearchType.Margin = new Padding(1);
            comboBoxSearchType.Name = "comboBoxSearchType";
            comboBoxSearchType.Size = new Size(796, 23);
            comboBoxSearchType.TabIndex = 3;
            // 
            // SearchResults
            // 
            SearchResults.FormattingEnabled = true;
            SearchResults.ItemHeight = 15;
            SearchResults.Location = new Point(93, 74);
            SearchResults.Margin = new Padding(1);
            SearchResults.Name = "SearchResults";
            SearchResults.Size = new Size(767, 154);
            SearchResults.TabIndex = 2;
            // 
            // SearchButton
            // 
            SearchButton.Location = new Point(93, 228);
            SearchButton.Margin = new Padding(1);
            SearchButton.Name = "SearchButton";
            SearchButton.Size = new Size(401, 21);
            SearchButton.TabIndex = 1;
            SearchButton.Text = "search";
            SearchButton.UseVisualStyleBackColor = true;
            SearchButton.Click += SearchButton_Click;
            // 
            // SearchBox
            // 
            SearchBox.BackColor = SystemColors.Highlight;
            SearchBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            SearchBox.Location = new Point(79, 39);
            SearchBox.Margin = new Padding(1);
            SearchBox.Name = "SearchBox";
            SearchBox.Size = new Size(796, 25);
            SearchBox.TabIndex = 0;
            SearchBox.Text = "Search...";
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(panel4);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Margin = new Padding(1);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(1);
            tabPage4.Size = new Size(970, 296);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Settings";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // panel4
            // 
            panel4.BackColor = Color.LightGray;
            panel4.Controls.Add(label2);
            panel4.Controls.Add(colorPickerButton);
            panel4.Controls.Add(textSizeTrackBar);
            panel4.Controls.Add(darkModeCheckBox);
            panel4.Location = new Point(2, 7);
            panel4.Margin = new Padding(1);
            panel4.Name = "panel4";
            panel4.Size = new Size(965, 285);
            panel4.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Showcard Gothic", 21.9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(399, 9);
            label2.Margin = new Padding(1, 0, 1, 0);
            label2.Name = "label2";
            label2.Size = new Size(231, 37);
            label2.TabIndex = 3;
            label2.Text = "Settings tab";
            // 
            // colorPickerButton
            // 
            colorPickerButton.Location = new Point(418, 61);
            colorPickerButton.Margin = new Padding(1);
            colorPickerButton.Name = "colorPickerButton";
            colorPickerButton.Size = new Size(77, 21);
            colorPickerButton.TabIndex = 2;
            colorPickerButton.Text = "color Picker";
            colorPickerButton.UseVisualStyleBackColor = true;
            // 
            // textSizeTrackBar
            // 
            textSizeTrackBar.Location = new Point(11, 15);
            textSizeTrackBar.Margin = new Padding(1);
            textSizeTrackBar.Minimum = 1;
            textSizeTrackBar.Name = "textSizeTrackBar";
            textSizeTrackBar.Size = new Size(107, 45);
            textSizeTrackBar.TabIndex = 1;
            textSizeTrackBar.Value = 1;
            // 
            // darkModeCheckBox
            // 
            darkModeCheckBox.AutoSize = true;
            darkModeCheckBox.Location = new Point(508, 64);
            darkModeCheckBox.Margin = new Padding(1);
            darkModeCheckBox.Name = "darkModeCheckBox";
            darkModeCheckBox.Size = new Size(83, 19);
            darkModeCheckBox.TabIndex = 0;
            darkModeCheckBox.Text = "dark Mode";
            darkModeCheckBox.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(990, 491);
            Controls.Add(tabControl1);
            Margin = new Padding(1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)studentPicture).EndInit();
            tabPage2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tabPage3.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            tabPage4.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)textSizeTrackBar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Panel panel1;
        private Panel panel2;
        private ListBox MessageRegular;
        private Label StudentMessage;
        private Button EditFavoritesButton;
        private CheckedListBox FavoriteSelector;
        private TextBox SearchBox;
        private Panel panel3;
        private ListBox SearchResults;
        private Button SearchButton;
        private ComboBox comboBoxSearchType;
        private Button SortByDateButton;
        private Button SortBySenderTypeButton;
        private Button SortByFavoriteButton;
        private Panel panel4;
        private Button colorPickerButton;
        private TrackBar textSizeTrackBar;
        private CheckBox darkModeCheckBox;
        private ColorDialog colorDialog1;
        private Label label2;
        private ListBox MessageStar;
        private ListBox coursesListBox;
        private TextBox NameStudent;
        private Label List1;
        private TextBox Namestudent2;
        private Label Lastname;
        private Button Editbutton;
        private Label label1;
        private Button PictureNew;
        private Label txtCredits;
        private PictureBox studentPicture;
        private TextBox creditStudent;
        private Label FirstName;
        private TextBox gmailStudent;
        private TextBox IdStudent;
        private Label gmail;
        private TextBox ageStudent;
        private Label age;
        private Label Id;
        private Label label3;
        private Button SendMessageButton;
        private Label label4;
    }
}
