namespace ID_GENERATOR
{
    partial class inputForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(inputForm));
            this.instructionLabel = new System.Windows.Forms.Label();
            this.personaBox = new System.Windows.Forms.GroupBox();
            this.yearBox = new System.Windows.Forms.ComboBox();
            this.dayBox = new System.Windows.Forms.ComboBox();
            this.monthBox = new System.Windows.Forms.ComboBox();
            this.birthDateLabel = new System.Windows.Forms.Label();
            this.contactInfo = new System.Windows.Forms.TextBox();
            this.contactLabel = new System.Windows.Forms.Label();
            this.sameAddressConfirmation = new System.Windows.Forms.CheckBox();
            this.parentGuardianFullAddressLabel = new System.Windows.Forms.Label();
            this.parentGuardianAddressLabel = new System.Windows.Forms.Label();
            this.parentGuardianAddressBox = new System.Windows.Forms.TextBox();
            this.profilePicBox = new System.Windows.Forms.PictureBox();
            this.profilePic = new System.Windows.Forms.Button();
            this.parentGuardianFullNameLabel = new System.Windows.Forms.Label();
            this.parentGuardianFirstNameBox = new System.Windows.Forms.TextBox();
            this.parentGuardianLastNameBox = new System.Windows.Forms.TextBox();
            this.parentGuardianLabel = new System.Windows.Forms.Label();
            this.studentFullAddressLabel = new System.Windows.Forms.Label();
            this.studAddressBox = new System.Windows.Forms.TextBox();
            this.studAddressLabel = new System.Windows.Forms.Label();
            this.studentFullNameLabel = new System.Windows.Forms.Label();
            this.studentMiddleNameBox = new System.Windows.Forms.TextBox();
            this.studentFirstNameBox = new System.Windows.Forms.TextBox();
            this.studentLastNameBox = new System.Windows.Forms.TextBox();
            this.nameLabel = new System.Windows.Forms.Label();
            this.academicBox = new System.Windows.Forms.GroupBox();
            this.studentLRN = new System.Windows.Forms.TextBox();
            this.studentLRNLabel = new System.Windows.Forms.Label();
            this.sectionBox = new System.Windows.Forms.TextBox();
            this.sectionLabel = new System.Windows.Forms.Label();
            this.gradeBox = new System.Windows.Forms.TextBox();
            this.gradeLabel = new System.Windows.Forms.Label();
            this.strandBox = new System.Windows.Forms.ComboBox();
            this.strandLabel = new System.Windows.Forms.Label();
            this.trackBox = new System.Windows.Forms.ComboBox();
            this.trackLabel = new System.Windows.Forms.Label();
            this.generateButton = new System.Windows.Forms.Button();
            this.resetButton = new System.Windows.Forms.Button();
            this.logOutButton = new System.Windows.Forms.Button();
            this.personaBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.profilePicBox)).BeginInit();
            this.academicBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // instructionLabel
            // 
            this.instructionLabel.AutoSize = true;
            this.instructionLabel.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.instructionLabel.ForeColor = System.Drawing.Color.Goldenrod;
            this.instructionLabel.Location = new System.Drawing.Point(12, 19);
            this.instructionLabel.Name = "instructionLabel";
            this.instructionLabel.Size = new System.Drawing.Size(274, 18);
            this.instructionLabel.TabIndex = 0;
            this.instructionLabel.Text = "Put all required informations below.";
            // 
            // personaBox
            // 
            this.personaBox.Controls.Add(this.yearBox);
            this.personaBox.Controls.Add(this.dayBox);
            this.personaBox.Controls.Add(this.monthBox);
            this.personaBox.Controls.Add(this.birthDateLabel);
            this.personaBox.Controls.Add(this.contactInfo);
            this.personaBox.Controls.Add(this.contactLabel);
            this.personaBox.Controls.Add(this.sameAddressConfirmation);
            this.personaBox.Controls.Add(this.parentGuardianFullAddressLabel);
            this.personaBox.Controls.Add(this.parentGuardianAddressLabel);
            this.personaBox.Controls.Add(this.parentGuardianAddressBox);
            this.personaBox.Controls.Add(this.profilePicBox);
            this.personaBox.Controls.Add(this.profilePic);
            this.personaBox.Controls.Add(this.parentGuardianFullNameLabel);
            this.personaBox.Controls.Add(this.parentGuardianFirstNameBox);
            this.personaBox.Controls.Add(this.parentGuardianLastNameBox);
            this.personaBox.Controls.Add(this.parentGuardianLabel);
            this.personaBox.Controls.Add(this.studentFullAddressLabel);
            this.personaBox.Controls.Add(this.studAddressBox);
            this.personaBox.Controls.Add(this.studAddressLabel);
            this.personaBox.Controls.Add(this.studentFullNameLabel);
            this.personaBox.Controls.Add(this.studentMiddleNameBox);
            this.personaBox.Controls.Add(this.studentFirstNameBox);
            this.personaBox.Controls.Add(this.studentLastNameBox);
            this.personaBox.Controls.Add(this.nameLabel);
            this.personaBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.personaBox.ForeColor = System.Drawing.Color.Gold;
            this.personaBox.Location = new System.Drawing.Point(15, 63);
            this.personaBox.Name = "personaBox";
            this.personaBox.Size = new System.Drawing.Size(469, 394);
            this.personaBox.TabIndex = 1;
            this.personaBox.TabStop = false;
            this.personaBox.Text = "Personal Information";
            // 
            // yearBox
            // 
            this.yearBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.yearBox.FormattingEnabled = true;
            this.yearBox.Items.AddRange(new object[] {
            "2021",
            "2020",
            "2019",
            "2018",
            "2017",
            "2016",
            "2015",
            "2014",
            "2013",
            "2012",
            "2011",
            "2010",
            "2009",
            "2008",
            "2007",
            "2006",
            "2005",
            "2004",
            "2003",
            "2002",
            "2001",
            "2000",
            "1999",
            "1998",
            "1997",
            "1996",
            "1995",
            "1994",
            "1993",
            "1992",
            "1991",
            "1990",
            "1989",
            "1988",
            "1987",
            "1986",
            "1985",
            "1984",
            "1983",
            "1982",
            "1981",
            "1980",
            "1979",
            "1978",
            "1977",
            "1976",
            "1975",
            "1974",
            "1973",
            "1972",
            "1971",
            "1970",
            "1969",
            "1968",
            "1967",
            "1966",
            "1965",
            "1964",
            "1963",
            "1962",
            "1961",
            "1960",
            "1959",
            "1958",
            "1957",
            "1956",
            "1955",
            "1954",
            "1953",
            "1952",
            "1951",
            "1950",
            "1949",
            "1948",
            "1947",
            "1946",
            "1945",
            "1944",
            "1943",
            "1942",
            "1941",
            "1940"});
            this.yearBox.Location = new System.Drawing.Point(259, 363);
            this.yearBox.Name = "yearBox";
            this.yearBox.Size = new System.Drawing.Size(72, 24);
            this.yearBox.TabIndex = 27;
            this.yearBox.Text = "--Year--";
            this.yearBox.SelectedIndexChanged += new System.EventHandler(this.yearBox_SelectedIndexChanged);
            // 
            // dayBox
            // 
            this.dayBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dayBox.FormattingEnabled = true;
            this.dayBox.Location = new System.Drawing.Point(188, 363);
            this.dayBox.Name = "dayBox";
            this.dayBox.Size = new System.Drawing.Size(65, 24);
            this.dayBox.TabIndex = 26;
            this.dayBox.Text = "--Day--";
            // 
            // monthBox
            // 
            this.monthBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.monthBox.FormattingEnabled = true;
            this.monthBox.Items.AddRange(new object[] {
            "January",
            "February",
            "March",
            "April",
            "May",
            "June",
            "July",
            "August",
            "September",
            "October",
            "November",
            "December"});
            this.monthBox.Location = new System.Drawing.Point(93, 363);
            this.monthBox.Name = "monthBox";
            this.monthBox.Size = new System.Drawing.Size(89, 24);
            this.monthBox.TabIndex = 25;
            this.monthBox.Text = "--Month--";
            this.monthBox.SelectedIndexChanged += new System.EventHandler(this.monthBox_SelectedIndexChanged);
            // 
            // birthDateLabel
            // 
            this.birthDateLabel.AutoSize = true;
            this.birthDateLabel.Location = new System.Drawing.Point(6, 366);
            this.birthDateLabel.Name = "birthDateLabel";
            this.birthDateLabel.Size = new System.Drawing.Size(70, 16);
            this.birthDateLabel.TabIndex = 24;
            this.birthDateLabel.Text = "Birthdate:";
            // 
            // contactInfo
            // 
            this.contactInfo.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contactInfo.Location = new System.Drawing.Point(93, 329);
            this.contactInfo.Name = "contactInfo";
            this.contactInfo.Size = new System.Drawing.Size(166, 22);
            this.contactInfo.TabIndex = 22;
            this.contactInfo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.contactInfo_KeyPress);
            // 
            // contactLabel
            // 
            this.contactLabel.AutoSize = true;
            this.contactLabel.Location = new System.Drawing.Point(6, 329);
            this.contactLabel.Name = "contactLabel";
            this.contactLabel.Size = new System.Drawing.Size(81, 16);
            this.contactLabel.TabIndex = 21;
            this.contactLabel.Text = "Contact No.";
            // 
            // sameAddressConfirmation
            // 
            this.sameAddressConfirmation.AutoSize = true;
            this.sameAddressConfirmation.Font = new System.Drawing.Font("Arial", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sameAddressConfirmation.ForeColor = System.Drawing.Color.Goldenrod;
            this.sameAddressConfirmation.Location = new System.Drawing.Point(71, 299);
            this.sameAddressConfirmation.Name = "sameAddressConfirmation";
            this.sameAddressConfirmation.Size = new System.Drawing.Size(338, 17);
            this.sameAddressConfirmation.TabIndex = 20;
            this.sameAddressConfirmation.Text = "Please put a check if you both living in the same address.";
            this.sameAddressConfirmation.UseVisualStyleBackColor = true;
            this.sameAddressConfirmation.CheckedChanged += new System.EventHandler(this.sameAddressConfirmation_CheckedChanged);
            // 
            // parentGuardianFullAddressLabel
            // 
            this.parentGuardianFullAddressLabel.AutoSize = true;
            this.parentGuardianFullAddressLabel.Font = new System.Drawing.Font("Arial", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.parentGuardianFullAddressLabel.ForeColor = System.Drawing.Color.Goldenrod;
            this.parentGuardianFullAddressLabel.Location = new System.Drawing.Point(75, 248);
            this.parentGuardianFullAddressLabel.Name = "parentGuardianFullAddressLabel";
            this.parentGuardianFullAddressLabel.Size = new System.Drawing.Size(371, 48);
            this.parentGuardianFullAddressLabel.TabIndex = 18;
            this.parentGuardianFullAddressLabel.Text = "(Unit Number, House/Building/Street Number, Street Name,\r\nBarangay/District Name," +
                " City/Municipality, Postal Code,\r\nMetro Manila/Province)";
            this.parentGuardianFullAddressLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // parentGuardianAddressLabel
            // 
            this.parentGuardianAddressLabel.AutoSize = true;
            this.parentGuardianAddressLabel.Location = new System.Drawing.Point(6, 222);
            this.parentGuardianAddressLabel.Name = "parentGuardianAddressLabel";
            this.parentGuardianAddressLabel.Size = new System.Drawing.Size(62, 16);
            this.parentGuardianAddressLabel.TabIndex = 16;
            this.parentGuardianAddressLabel.Text = "Address:";
            // 
            // parentGuardianAddressBox
            // 
            this.parentGuardianAddressBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.parentGuardianAddressBox.Location = new System.Drawing.Point(71, 219);
            this.parentGuardianAddressBox.Name = "parentGuardianAddressBox";
            this.parentGuardianAddressBox.Size = new System.Drawing.Size(372, 22);
            this.parentGuardianAddressBox.TabIndex = 15;
            // 
            // profilePicBox
            // 
            this.profilePicBox.Location = new System.Drawing.Point(302, 18);
            this.profilePicBox.Name = "profilePicBox";
            this.profilePicBox.Size = new System.Drawing.Size(29, 23);
            this.profilePicBox.TabIndex = 13;
            this.profilePicBox.TabStop = false;
            // 
            // profilePic
            // 
            this.profilePic.BackColor = System.Drawing.Color.Maroon;
            this.profilePic.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profilePic.Location = new System.Drawing.Point(337, 18);
            this.profilePic.Name = "profilePic";
            this.profilePic.Size = new System.Drawing.Size(107, 23);
            this.profilePic.TabIndex = 12;
            this.profilePic.Text = "Upload Photo";
            this.profilePic.UseVisualStyleBackColor = false;
            this.profilePic.Click += new System.EventHandler(this.profilePic_Click);
            // 
            // parentGuardianFullNameLabel
            // 
            this.parentGuardianFullNameLabel.AutoSize = true;
            this.parentGuardianFullNameLabel.Font = new System.Drawing.Font("Arial", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.parentGuardianFullNameLabel.ForeColor = System.Drawing.Color.Goldenrod;
            this.parentGuardianFullNameLabel.Location = new System.Drawing.Point(136, 197);
            this.parentGuardianFullNameLabel.Name = "parentGuardianFullNameLabel";
            this.parentGuardianFullNameLabel.Size = new System.Drawing.Size(254, 16);
            this.parentGuardianFullNameLabel.TabIndex = 11;
            this.parentGuardianFullNameLabel.Text = "(       Last Name              First Name      )";
            // 
            // parentGuardianFirstNameBox
            // 
            this.parentGuardianFirstNameBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.parentGuardianFirstNameBox.Location = new System.Drawing.Point(265, 172);
            this.parentGuardianFirstNameBox.Name = "parentGuardianFirstNameBox";
            this.parentGuardianFirstNameBox.Size = new System.Drawing.Size(120, 22);
            this.parentGuardianFirstNameBox.TabIndex = 10;
            this.parentGuardianFirstNameBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // parentGuardianLastNameBox
            // 
            this.parentGuardianLastNameBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.parentGuardianLastNameBox.Location = new System.Drawing.Point(139, 172);
            this.parentGuardianLastNameBox.Name = "parentGuardianLastNameBox";
            this.parentGuardianLastNameBox.Size = new System.Drawing.Size(120, 22);
            this.parentGuardianLastNameBox.TabIndex = 9;
            this.parentGuardianLastNameBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // parentGuardianLabel
            // 
            this.parentGuardianLabel.AutoSize = true;
            this.parentGuardianLabel.Location = new System.Drawing.Point(6, 167);
            this.parentGuardianLabel.Name = "parentGuardianLabel";
            this.parentGuardianLabel.Size = new System.Drawing.Size(113, 32);
            this.parentGuardianLabel.TabIndex = 8;
            this.parentGuardianLabel.Text = "Parent/Guardian\r\nName:";
            this.parentGuardianLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // studentFullAddressLabel
            // 
            this.studentFullAddressLabel.AutoSize = true;
            this.studentFullAddressLabel.Font = new System.Drawing.Font("Arial", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentFullAddressLabel.ForeColor = System.Drawing.Color.Goldenrod;
            this.studentFullAddressLabel.Location = new System.Drawing.Point(72, 119);
            this.studentFullAddressLabel.Name = "studentFullAddressLabel";
            this.studentFullAddressLabel.Size = new System.Drawing.Size(371, 48);
            this.studentFullAddressLabel.TabIndex = 7;
            this.studentFullAddressLabel.Text = "(Unit Number, House/Building/Street Number, Street Name,\r\nBarangay/District Name," +
                " City/Municipality, Postal Code,\r\nMetro Manila/Province)";
            this.studentFullAddressLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // studAddressBox
            // 
            this.studAddressBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studAddressBox.Location = new System.Drawing.Point(71, 94);
            this.studAddressBox.Name = "studAddressBox";
            this.studAddressBox.Size = new System.Drawing.Size(372, 22);
            this.studAddressBox.TabIndex = 6;
            // 
            // studAddressLabel
            // 
            this.studAddressLabel.AutoSize = true;
            this.studAddressLabel.Location = new System.Drawing.Point(6, 97);
            this.studAddressLabel.Name = "studAddressLabel";
            this.studAddressLabel.Size = new System.Drawing.Size(62, 16);
            this.studAddressLabel.TabIndex = 5;
            this.studAddressLabel.Text = "Address:";
            // 
            // studentFullNameLabel
            // 
            this.studentFullNameLabel.AutoSize = true;
            this.studentFullNameLabel.Font = new System.Drawing.Font("Arial", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentFullNameLabel.ForeColor = System.Drawing.Color.Goldenrod;
            this.studentFullNameLabel.Location = new System.Drawing.Point(68, 74);
            this.studentFullNameLabel.Name = "studentFullNameLabel";
            this.studentFullNameLabel.Size = new System.Drawing.Size(376, 16);
            this.studentFullNameLabel.TabIndex = 4;
            this.studentFullNameLabel.Text = "(       Last Name              First Name             Middle Name   )";
            // 
            // studentMiddleNameBox
            // 
            this.studentMiddleNameBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentMiddleNameBox.Location = new System.Drawing.Point(323, 49);
            this.studentMiddleNameBox.Name = "studentMiddleNameBox";
            this.studentMiddleNameBox.Size = new System.Drawing.Size(120, 22);
            this.studentMiddleNameBox.TabIndex = 3;
            this.studentMiddleNameBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // studentFirstNameBox
            // 
            this.studentFirstNameBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentFirstNameBox.Location = new System.Drawing.Point(197, 49);
            this.studentFirstNameBox.Name = "studentFirstNameBox";
            this.studentFirstNameBox.Size = new System.Drawing.Size(120, 22);
            this.studentFirstNameBox.TabIndex = 2;
            this.studentFirstNameBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // studentLastNameBox
            // 
            this.studentLastNameBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentLastNameBox.Location = new System.Drawing.Point(71, 49);
            this.studentLastNameBox.Name = "studentLastNameBox";
            this.studentLastNameBox.Size = new System.Drawing.Size(120, 22);
            this.studentLastNameBox.TabIndex = 1;
            this.studentLastNameBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new System.Drawing.Point(6, 52);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(49, 16);
            this.nameLabel.TabIndex = 0;
            this.nameLabel.Text = "Name:";
            // 
            // academicBox
            // 
            this.academicBox.Controls.Add(this.studentLRN);
            this.academicBox.Controls.Add(this.studentLRNLabel);
            this.academicBox.Controls.Add(this.sectionBox);
            this.academicBox.Controls.Add(this.sectionLabel);
            this.academicBox.Controls.Add(this.gradeBox);
            this.academicBox.Controls.Add(this.gradeLabel);
            this.academicBox.Controls.Add(this.strandBox);
            this.academicBox.Controls.Add(this.strandLabel);
            this.academicBox.Controls.Add(this.trackBox);
            this.academicBox.Controls.Add(this.trackLabel);
            this.academicBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.academicBox.ForeColor = System.Drawing.Color.Gold;
            this.academicBox.Location = new System.Drawing.Point(15, 464);
            this.academicBox.Name = "academicBox";
            this.academicBox.Size = new System.Drawing.Size(469, 161);
            this.academicBox.TabIndex = 2;
            this.academicBox.TabStop = false;
            this.academicBox.Text = "Academic Information";
            // 
            // studentLRN
            // 
            this.studentLRN.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentLRN.Location = new System.Drawing.Point(61, 124);
            this.studentLRN.Name = "studentLRN";
            this.studentLRN.Size = new System.Drawing.Size(231, 22);
            this.studentLRN.TabIndex = 9;
            this.studentLRN.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.studentLRN_KeyPress);
            // 
            // studentLRNLabel
            // 
            this.studentLRNLabel.AutoSize = true;
            this.studentLRNLabel.Location = new System.Drawing.Point(9, 127);
            this.studentLRNLabel.Name = "studentLRNLabel";
            this.studentLRNLabel.Size = new System.Drawing.Size(38, 16);
            this.studentLRNLabel.TabIndex = 8;
            this.studentLRNLabel.Text = "LRN:";
            // 
            // sectionBox
            // 
            this.sectionBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sectionBox.Location = new System.Drawing.Point(261, 81);
            this.sectionBox.Name = "sectionBox";
            this.sectionBox.Size = new System.Drawing.Size(100, 22);
            this.sectionBox.TabIndex = 7;
            this.sectionBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // sectionLabel
            // 
            this.sectionLabel.AutoSize = true;
            this.sectionLabel.Location = new System.Drawing.Point(201, 84);
            this.sectionLabel.Name = "sectionLabel";
            this.sectionLabel.Size = new System.Drawing.Size(60, 16);
            this.sectionLabel.TabIndex = 6;
            this.sectionLabel.Text = "Section:";
            // 
            // gradeBox
            // 
            this.gradeBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gradeBox.Location = new System.Drawing.Point(61, 81);
            this.gradeBox.Name = "gradeBox";
            this.gradeBox.Size = new System.Drawing.Size(100, 22);
            this.gradeBox.TabIndex = 5;
            this.gradeBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // gradeLabel
            // 
            this.gradeLabel.AutoSize = true;
            this.gradeLabel.Location = new System.Drawing.Point(9, 84);
            this.gradeLabel.Name = "gradeLabel";
            this.gradeLabel.Size = new System.Drawing.Size(51, 16);
            this.gradeLabel.TabIndex = 4;
            this.gradeLabel.Text = "Grade:";
            // 
            // strandBox
            // 
            this.strandBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.strandBox.FormattingEnabled = true;
            this.strandBox.Location = new System.Drawing.Point(261, 36);
            this.strandBox.Name = "strandBox";
            this.strandBox.Size = new System.Drawing.Size(121, 24);
            this.strandBox.TabIndex = 3;
            this.strandBox.Text = "--Strand--";
            // 
            // strandLabel
            // 
            this.strandLabel.AutoSize = true;
            this.strandLabel.Location = new System.Drawing.Point(201, 39);
            this.strandLabel.Name = "strandLabel";
            this.strandLabel.Size = new System.Drawing.Size(54, 16);
            this.strandLabel.TabIndex = 2;
            this.strandLabel.Text = "Strand:";
            // 
            // trackBox
            // 
            this.trackBox.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.trackBox.FormattingEnabled = true;
            this.trackBox.Items.AddRange(new object[] {
            "ACADEMIC",
            "TVL",
            "ADT",
            "SPORTS"});
            this.trackBox.Location = new System.Drawing.Point(61, 36);
            this.trackBox.Name = "trackBox";
            this.trackBox.Size = new System.Drawing.Size(121, 24);
            this.trackBox.TabIndex = 1;
            this.trackBox.Text = "--Track--";
            this.trackBox.SelectedIndexChanged += new System.EventHandler(this.trackBox_SelectedIndexChanged);
            // 
            // trackLabel
            // 
            this.trackLabel.AutoSize = true;
            this.trackLabel.Location = new System.Drawing.Point(9, 39);
            this.trackLabel.Name = "trackLabel";
            this.trackLabel.Size = new System.Drawing.Size(46, 16);
            this.trackLabel.TabIndex = 0;
            this.trackLabel.Text = "Track:";
            // 
            // generateButton
            // 
            this.generateButton.BackColor = System.Drawing.Color.Maroon;
            this.generateButton.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.generateButton.ForeColor = System.Drawing.Color.Gold;
            this.generateButton.Location = new System.Drawing.Point(154, 631);
            this.generateButton.Name = "generateButton";
            this.generateButton.Size = new System.Drawing.Size(80, 23);
            this.generateButton.TabIndex = 3;
            this.generateButton.Text = "GENERATE";
            this.generateButton.UseVisualStyleBackColor = false;
            this.generateButton.Click += new System.EventHandler(this.generateButton_Click);
            // 
            // resetButton
            // 
            this.resetButton.BackColor = System.Drawing.Color.Maroon;
            this.resetButton.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resetButton.ForeColor = System.Drawing.Color.Gold;
            this.resetButton.Location = new System.Drawing.Point(240, 631);
            this.resetButton.Name = "resetButton";
            this.resetButton.Size = new System.Drawing.Size(80, 23);
            this.resetButton.TabIndex = 4;
            this.resetButton.Text = "RESET";
            this.resetButton.UseVisualStyleBackColor = false;
            this.resetButton.Click += new System.EventHandler(this.resetButton_Click);
            // 
            // logOutButton
            // 
            this.logOutButton.BackColor = System.Drawing.Color.Maroon;
            this.logOutButton.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logOutButton.ForeColor = System.Drawing.Color.Gold;
            this.logOutButton.Location = new System.Drawing.Point(404, 19);
            this.logOutButton.Name = "logOutButton";
            this.logOutButton.Size = new System.Drawing.Size(80, 23);
            this.logOutButton.TabIndex = 5;
            this.logOutButton.Text = "LOGOUT";
            this.logOutButton.UseVisualStyleBackColor = false;
            this.logOutButton.Click += new System.EventHandler(this.logOutButton_Click);
            // 
            // inputForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Maroon;
            this.ClientSize = new System.Drawing.Size(516, 661);
            this.ControlBox = false;
            this.Controls.Add(this.logOutButton);
            this.Controls.Add(this.resetButton);
            this.Controls.Add(this.generateButton);
            this.Controls.Add(this.academicBox);
            this.Controls.Add(this.personaBox);
            this.Controls.Add(this.instructionLabel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "inputForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "INPUT FORM";
            this.personaBox.ResumeLayout(false);
            this.personaBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.profilePicBox)).EndInit();
            this.academicBox.ResumeLayout(false);
            this.academicBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label instructionLabel;
        private System.Windows.Forms.GroupBox personaBox;
        private System.Windows.Forms.Label parentGuardianFullNameLabel;
        private System.Windows.Forms.TextBox parentGuardianFirstNameBox;
        private System.Windows.Forms.TextBox parentGuardianLastNameBox;
        private System.Windows.Forms.Label parentGuardianLabel;
        private System.Windows.Forms.Label studentFullAddressLabel;
        private System.Windows.Forms.TextBox studAddressBox;
        private System.Windows.Forms.Label studAddressLabel;
        private System.Windows.Forms.Label studentFullNameLabel;
        private System.Windows.Forms.TextBox studentMiddleNameBox;
        private System.Windows.Forms.TextBox studentFirstNameBox;
        private System.Windows.Forms.TextBox studentLastNameBox;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.GroupBox academicBox;
        private System.Windows.Forms.Label trackLabel;
        private System.Windows.Forms.TextBox studentLRN;
        private System.Windows.Forms.Label studentLRNLabel;
        private System.Windows.Forms.TextBox sectionBox;
        private System.Windows.Forms.Label sectionLabel;
        private System.Windows.Forms.TextBox gradeBox;
        private System.Windows.Forms.Label gradeLabel;
        private System.Windows.Forms.ComboBox strandBox;
        private System.Windows.Forms.Label strandLabel;
        private System.Windows.Forms.ComboBox trackBox;
        private System.Windows.Forms.Button generateButton;
        private System.Windows.Forms.Button resetButton;
        private System.Windows.Forms.Button logOutButton;
        private System.Windows.Forms.Button profilePic;
        private System.Windows.Forms.PictureBox profilePicBox;
        private System.Windows.Forms.TextBox parentGuardianAddressBox;
        private System.Windows.Forms.Label parentGuardianAddressLabel;
        private System.Windows.Forms.Label parentGuardianFullAddressLabel;
        private System.Windows.Forms.CheckBox sameAddressConfirmation;
        private System.Windows.Forms.TextBox contactInfo;
        private System.Windows.Forms.Label contactLabel;
        private System.Windows.Forms.ComboBox yearBox;
        private System.Windows.Forms.ComboBox dayBox;
        private System.Windows.Forms.ComboBox monthBox;
        private System.Windows.Forms.Label birthDateLabel;
    }
}