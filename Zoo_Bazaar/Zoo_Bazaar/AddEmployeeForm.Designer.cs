namespace Zoo_Bazaar
{
	partial class AddEmployeeForm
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
            textBoxBSN = new TextBox();
            BSNLabel = new Label();
            DateofbirthLabel = new Label();
            textBoxHomeAdress = new TextBox();
            HomeAdressLabel = new Label();
            textBoxEmail = new TextBox();
            EmailLabel = new Label();
            textBoxPhoneNumber = new TextBox();
            PhoneNumberLabel = new Label();
            comboBoxGender = new ComboBox();
            GenderLabel = new Label();
            textBoxName = new TextBox();
            FullNameLabel = new Label();
            textBoxID = new TextBox();
            EmployeeIDLabel = new Label();
            EmployeeDataLabel = new Label();
            dataGridView1 = new DataGridView();
            AddEmployeePicture = new PictureBox();
            textBoxEmergencyRelationship = new TextBox();
            EmergencyRelationshipLabel = new Label();
            textBoxEmergencyName = new TextBox();
            label2 = new Label();
            EmergencyNameLabel = new Label();
            textBoxEmergencyPhone = new TextBox();
            comboBoxJobPosition = new ComboBox();
            JobPositionLabel = new Label();
            AddEmployeeBtn = new Button();
            ImportDataBtn = new Button();
            UpdateDataBtn = new Button();
            TerminateContract = new Button();
            LblEmergencyContact = new Label();
            dtpYearOfEntry = new DateTimePicker();
            label1 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AddEmployeePicture).BeginInit();
            SuspendLayout();
            // 
            // textBoxBSN
            // 
            textBoxBSN.Font = new Font("Century Gothic", 16.125F);
            textBoxBSN.Location = new Point(362, 1207);
            textBoxBSN.Margin = new Padding(2);
            textBoxBSN.Multiline = true;
            textBoxBSN.Name = "textBoxBSN";
            textBoxBSN.Size = new Size(338, 70);
            textBoxBSN.TabIndex = 17;
            // 
            // BSNLabel
            // 
            BSNLabel.AutoSize = true;
            BSNLabel.Font = new Font("Century Gothic", 16.125F);
            BSNLabel.Location = new Point(11, 1210);
            BSNLabel.Margin = new Padding(2, 0, 2, 0);
            BSNLabel.Name = "BSNLabel";
            BSNLabel.Size = new Size(111, 52);
            BSNLabel.TabIndex = 16;
            BSNLabel.Text = "BSN:";
            // 
            // DateofbirthLabel
            // 
            DateofbirthLabel.AutoSize = true;
            DateofbirthLabel.Font = new Font("Century Gothic", 16.125F);
            DateofbirthLabel.Location = new Point(11, 1118);
            DateofbirthLabel.Margin = new Padding(2, 0, 2, 0);
            DateofbirthLabel.Name = "DateofbirthLabel";
            DateofbirthLabel.Size = new Size(293, 52);
            DateofbirthLabel.TabIndex = 14;
            DateofbirthLabel.Text = "Date of birth:";
            // 
            // textBoxHomeAdress
            // 
            textBoxHomeAdress.Font = new Font("Century Gothic", 16.125F);
            textBoxHomeAdress.Location = new Point(362, 1037);
            textBoxHomeAdress.Margin = new Padding(2);
            textBoxHomeAdress.Multiline = true;
            textBoxHomeAdress.Name = "textBoxHomeAdress";
            textBoxHomeAdress.Size = new Size(338, 61);
            textBoxHomeAdress.TabIndex = 13;
            // 
            // HomeAdressLabel
            // 
            HomeAdressLabel.AutoSize = true;
            HomeAdressLabel.Font = new Font("Century Gothic", 16.125F);
            HomeAdressLabel.Location = new Point(11, 1046);
            HomeAdressLabel.Margin = new Padding(2, 0, 2, 0);
            HomeAdressLabel.Name = "HomeAdressLabel";
            HomeAdressLabel.Size = new Size(304, 52);
            HomeAdressLabel.TabIndex = 12;
            HomeAdressLabel.Text = "Home Adress:";
            // 
            // textBoxEmail
            // 
            textBoxEmail.Font = new Font("Century Gothic", 16.125F);
            textBoxEmail.Location = new Point(362, 963);
            textBoxEmail.Margin = new Padding(2);
            textBoxEmail.Multiline = true;
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(338, 61);
            textBoxEmail.TabIndex = 11;
            // 
            // EmailLabel
            // 
            EmailLabel.AutoSize = true;
            EmailLabel.Font = new Font("Century Gothic", 16.125F);
            EmailLabel.Location = new Point(11, 966);
            EmailLabel.Margin = new Padding(2, 0, 2, 0);
            EmailLabel.Name = "EmailLabel";
            EmailLabel.Size = new Size(144, 52);
            EmailLabel.TabIndex = 10;
            EmailLabel.Text = "Email:";
            // 
            // textBoxPhoneNumber
            // 
            textBoxPhoneNumber.Font = new Font("Century Gothic", 16.125F);
            textBoxPhoneNumber.Location = new Point(362, 872);
            textBoxPhoneNumber.Margin = new Padding(2);
            textBoxPhoneNumber.Multiline = true;
            textBoxPhoneNumber.Name = "textBoxPhoneNumber";
            textBoxPhoneNumber.Size = new Size(338, 67);
            textBoxPhoneNumber.TabIndex = 9;
            // 
            // PhoneNumberLabel
            // 
            PhoneNumberLabel.AutoSize = true;
            PhoneNumberLabel.Font = new Font("Century Gothic", 16.125F);
            PhoneNumberLabel.Location = new Point(11, 875);
            PhoneNumberLabel.Margin = new Padding(2, 0, 2, 0);
            PhoneNumberLabel.Name = "PhoneNumberLabel";
            PhoneNumberLabel.Size = new Size(347, 52);
            PhoneNumberLabel.TabIndex = 8;
            PhoneNumberLabel.Text = "Phone Number:";
            // 
            // comboBoxGender
            // 
            comboBoxGender.Font = new Font("Century Gothic", 16.125F);
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "Male", "Female" });
            comboBoxGender.Location = new Point(362, 793);
            comboBoxGender.Margin = new Padding(2);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(338, 60);
            comboBoxGender.TabIndex = 7;
            // 
            // GenderLabel
            // 
            GenderLabel.AutoSize = true;
            GenderLabel.Font = new Font("Century Gothic", 16.125F);
            GenderLabel.Location = new Point(11, 796);
            GenderLabel.Margin = new Padding(2, 0, 2, 0);
            GenderLabel.Name = "GenderLabel";
            GenderLabel.Size = new Size(194, 52);
            GenderLabel.TabIndex = 6;
            GenderLabel.Text = "Gender:";
            // 
            // textBoxName
            // 
            textBoxName.Font = new Font("Century Gothic", 16.125F);
            textBoxName.Location = new Point(362, 712);
            textBoxName.Margin = new Padding(2);
            textBoxName.Multiline = true;
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(338, 64);
            textBoxName.TabIndex = 5;
            // 
            // FullNameLabel
            // 
            FullNameLabel.AutoSize = true;
            FullNameLabel.Font = new Font("Century Gothic", 16.125F);
            FullNameLabel.Location = new Point(11, 712);
            FullNameLabel.Margin = new Padding(2, 0, 2, 0);
            FullNameLabel.Name = "FullNameLabel";
            FullNameLabel.Size = new Size(240, 52);
            FullNameLabel.TabIndex = 4;
            FullNameLabel.Text = "Full Name:";
            // 
            // textBoxID
            // 
            textBoxID.Font = new Font("Century Gothic", 16.125F);
            textBoxID.Location = new Point(362, 641);
            textBoxID.Margin = new Padding(2);
            textBoxID.Multiline = true;
            textBoxID.Name = "textBoxID";
            textBoxID.Size = new Size(338, 64);
            textBoxID.TabIndex = 3;
            // 
            // EmployeeIDLabel
            // 
            EmployeeIDLabel.AutoSize = true;
            EmployeeIDLabel.Font = new Font("Century Gothic", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EmployeeIDLabel.Location = new Point(11, 644);
            EmployeeIDLabel.Margin = new Padding(2, 0, 2, 0);
            EmployeeIDLabel.Name = "EmployeeIDLabel";
            EmployeeIDLabel.Size = new Size(297, 52);
            EmployeeIDLabel.TabIndex = 2;
            EmployeeIDLabel.Text = "Employee ID:";
            // 
            // EmployeeDataLabel
            // 
            EmployeeDataLabel.AutoSize = true;
            EmployeeDataLabel.Font = new Font("Century Gothic", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EmployeeDataLabel.Location = new Point(44, 36);
            EmployeeDataLabel.Margin = new Padding(2, 0, 2, 0);
            EmployeeDataLabel.Name = "EmployeeDataLabel";
            EmployeeDataLabel.Size = new Size(286, 44);
            EmployeeDataLabel.TabIndex = 0;
            EmployeeDataLabel.Text = "EmployeeData";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.WhiteSmoke;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(11, 82);
            dataGridView1.Margin = new Padding(2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(2608, 536);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            // 
            // AddEmployeePicture
            // 
            AddEmployeePicture.BorderStyle = BorderStyle.FixedSingle;
            AddEmployeePicture.Location = new Point(781, 976);
            AddEmployeePicture.Margin = new Padding(2);
            AddEmployeePicture.Name = "AddEmployeePicture";
            AddEmployeePicture.Size = new Size(1372, 654);
            AddEmployeePicture.SizeMode = PictureBoxSizeMode.StretchImage;
            AddEmployeePicture.TabIndex = 29;
            AddEmployeePicture.TabStop = false;
            AddEmployeePicture.Click += AddEmployeePicture_Click;
            // 
            // textBoxEmergencyRelationship
            // 
            textBoxEmergencyRelationship.Font = new Font("Century Gothic", 16.125F);
            textBoxEmergencyRelationship.Location = new Point(1103, 887);
            textBoxEmergencyRelationship.Margin = new Padding(2);
            textBoxEmergencyRelationship.Multiline = true;
            textBoxEmergencyRelationship.Name = "textBoxEmergencyRelationship";
            textBoxEmergencyRelationship.Size = new Size(338, 64);
            textBoxEmergencyRelationship.TabIndex = 26;
            // 
            // EmergencyRelationshipLabel
            // 
            EmergencyRelationshipLabel.AutoSize = true;
            EmergencyRelationshipLabel.Font = new Font("Century Gothic", 16.125F);
            EmergencyRelationshipLabel.Location = new Point(752, 887);
            EmergencyRelationshipLabel.Margin = new Padding(2, 0, 2, 0);
            EmergencyRelationshipLabel.Name = "EmergencyRelationshipLabel";
            EmergencyRelationshipLabel.Size = new Size(283, 52);
            EmergencyRelationshipLabel.TabIndex = 25;
            EmergencyRelationshipLabel.Text = "Relationship:";
            // 
            // textBoxEmergencyName
            // 
            textBoxEmergencyName.Font = new Font("Century Gothic", 16.125F);
            textBoxEmergencyName.Location = new Point(1103, 796);
            textBoxEmergencyName.Margin = new Padding(2);
            textBoxEmergencyName.Multiline = true;
            textBoxEmergencyName.Name = "textBoxEmergencyName";
            textBoxEmergencyName.Size = new Size(338, 64);
            textBoxEmergencyName.TabIndex = 24;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 16.125F);
            label2.Location = new Point(752, 710);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(347, 52);
            label2.TabIndex = 21;
            label2.Text = "Phone Number:";
            // 
            // EmergencyNameLabel
            // 
            EmergencyNameLabel.AutoSize = true;
            EmergencyNameLabel.Font = new Font("Century Gothic", 16.125F);
            EmergencyNameLabel.Location = new Point(752, 793);
            EmergencyNameLabel.Margin = new Padding(2, 0, 2, 0);
            EmergencyNameLabel.Name = "EmergencyNameLabel";
            EmergencyNameLabel.Size = new Size(240, 52);
            EmergencyNameLabel.TabIndex = 23;
            EmergencyNameLabel.Text = "Full Name:";
            // 
            // textBoxEmergencyPhone
            // 
            textBoxEmergencyPhone.Font = new Font("Century Gothic", 16.125F);
            textBoxEmergencyPhone.Location = new Point(1103, 712);
            textBoxEmergencyPhone.Margin = new Padding(2);
            textBoxEmergencyPhone.Multiline = true;
            textBoxEmergencyPhone.Name = "textBoxEmergencyPhone";
            textBoxEmergencyPhone.Size = new Size(338, 64);
            textBoxEmergencyPhone.TabIndex = 22;
            // 
            // comboBoxJobPosition
            // 
            comboBoxJobPosition.Font = new Font("Century Gothic", 16.125F);
            comboBoxJobPosition.FormattingEnabled = true;
            comboBoxJobPosition.Items.AddRange(new object[] { "Caretaker", "Manager", "Receptionist" });
            comboBoxJobPosition.Location = new Point(362, 1292);
            comboBoxJobPosition.Margin = new Padding(2);
            comboBoxJobPosition.Name = "comboBoxJobPosition";
            comboBoxJobPosition.Size = new Size(338, 60);
            comboBoxJobPosition.TabIndex = 27;
            // 
            // JobPositionLabel
            // 
            JobPositionLabel.AutoSize = true;
            JobPositionLabel.Font = new Font("Century Gothic", 16.125F);
            JobPositionLabel.Location = new Point(11, 1292);
            JobPositionLabel.Margin = new Padding(2, 0, 2, 0);
            JobPositionLabel.Name = "JobPositionLabel";
            JobPositionLabel.Size = new Size(279, 52);
            JobPositionLabel.TabIndex = 26;
            JobPositionLabel.Text = "Job Position:";
            // 
            // AddEmployeeBtn
            // 
            AddEmployeeBtn.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddEmployeeBtn.Location = new Point(2187, 695);
            AddEmployeeBtn.Name = "AddEmployeeBtn";
            AddEmployeeBtn.Size = new Size(432, 150);
            AddEmployeeBtn.TabIndex = 34;
            AddEmployeeBtn.Text = "Add Employee ";
            AddEmployeeBtn.UseVisualStyleBackColor = true;
            AddEmployeeBtn.Click += AddEmployeeBtn_Click;
            // 
            // ImportDataBtn
            // 
            ImportDataBtn.Location = new Point(1340, 1656);
            ImportDataBtn.Name = "ImportDataBtn";
            ImportDataBtn.Size = new Size(252, 45);
            ImportDataBtn.TabIndex = 34;
            ImportDataBtn.Text = "Import Profile";
            ImportDataBtn.UseVisualStyleBackColor = true;
            ImportDataBtn.Click += ImportDataBtn_Click;
            // 
            // UpdateDataBtn
            // 
            UpdateDataBtn.Location = new Point(2187, 868);
            UpdateDataBtn.Name = "UpdateDataBtn";
            UpdateDataBtn.Size = new Size(432, 150);
            UpdateDataBtn.TabIndex = 34;
            UpdateDataBtn.Text = "Update Data";
            UpdateDataBtn.UseVisualStyleBackColor = true;
            UpdateDataBtn.Click += UpdateDataBtn_Click;
            // 
            // TerminateContract
            // 
            TerminateContract.Location = new Point(2187, 1046);
            TerminateContract.Name = "TerminateContract";
            TerminateContract.Size = new Size(432, 150);
            TerminateContract.TabIndex = 34;
            TerminateContract.Text = "Terminate Contract";
            TerminateContract.UseVisualStyleBackColor = true;
            TerminateContract.Click += TerminateContract_Click;
            // 
            // LblEmergencyContact
            // 
            LblEmergencyContact.AutoSize = true;
            LblEmergencyContact.Font = new Font("Century Gothic", 16.125F);
            LblEmergencyContact.Location = new Point(862, 641);
            LblEmergencyContact.Margin = new Padding(2, 0, 2, 0);
            LblEmergencyContact.Name = "LblEmergencyContact";
            LblEmergencyContact.Size = new Size(536, 52);
            LblEmergencyContact.TabIndex = 21;
            LblEmergencyContact.Text = "Emergency Contact info";
            // 
            // dtpYearOfEntry
            // 
            dtpYearOfEntry.CalendarFont = new Font("Century Gothic", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpYearOfEntry.CustomFormat = "dd/MM/yyyy";
            dtpYearOfEntry.Font = new Font("Century Gothic", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpYearOfEntry.Format = DateTimePickerFormat.Custom;
            dtpYearOfEntry.Location = new Point(362, 1118);
            dtpYearOfEntry.Margin = new Padding(5);
            dtpYearOfEntry.Name = "dtpYearOfEntry";
            dtpYearOfEntry.Size = new Size(338, 60);
            dtpYearOfEntry.TabIndex = 35;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(748, 47);
            label1.Name = "label1";
            label1.Size = new Size(409, 30);
            label1.TabIndex = 36;
            label1.Text = "Currently showing 'Employees' list";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(1619, 652);
            button1.Name = "button1";
            button1.Size = new Size(518, 63);
            button1.TabIndex = 37;
            button1.Text = "Switch to Deleted Employees";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // AddEmployeeForm
            // 
            AutoScaleDimensions = new SizeF(14F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(2884, 1759);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(dtpYearOfEntry);
            Controls.Add(textBoxEmergencyRelationship);
            Controls.Add(UpdateDataBtn);
            Controls.Add(EmergencyRelationshipLabel);
            Controls.Add(TerminateContract);
            Controls.Add(textBoxEmergencyName);
            Controls.Add(ImportDataBtn);
            Controls.Add(LblEmergencyContact);
            Controls.Add(label2);
            Controls.Add(EmergencyNameLabel);
            Controls.Add(AddEmployeeBtn);
            Controls.Add(textBoxEmergencyPhone);
            Controls.Add(AddEmployeePicture);
            Controls.Add(comboBoxJobPosition);
            Controls.Add(JobPositionLabel);
            Controls.Add(EmployeeDataLabel);
            Controls.Add(dataGridView1);
            Controls.Add(EmployeeIDLabel);
            Controls.Add(textBoxID);
            Controls.Add(FullNameLabel);
            Controls.Add(textBoxName);
            Controls.Add(GenderLabel);
            Controls.Add(textBoxBSN);
            Controls.Add(comboBoxGender);
            Controls.Add(BSNLabel);
            Controls.Add(PhoneNumberLabel);
            Controls.Add(textBoxPhoneNumber);
            Controls.Add(DateofbirthLabel);
            Controls.Add(EmailLabel);
            Controls.Add(textBoxHomeAdress);
            Controls.Add(textBoxEmail);
            Controls.Add(HomeAdressLabel);
            Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AddEmployeeForm";
            Text = "AddEmployeeForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)AddEmployeePicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBoxBSN;
        private Label BSNLabel;
        private Label DateofbirthLabel;
        private TextBox textBoxHomeAdress;
        private Label HomeAdressLabel;
        private TextBox textBoxEmail;
        private Label EmailLabel;
        private TextBox textBoxPhoneNumber;
        private Label PhoneNumberLabel;
        private ComboBox comboBoxGender;
        private Label GenderLabel;
        private TextBox textBoxName;
        private Label FullNameLabel;
        private TextBox textBoxID;
        private Label EmployeeIDLabel;
        private Label EmployeeDataLabel;
        private DataGridView dataGridView1;
        private PictureBox AddEmployeePicture;
        private TextBox textBoxEmergencyRelationship;
        private Label EmergencyRelationshipLabel;
        private TextBox textBoxEmergencyName;
        private Label label2;
        private Label EmergencyNameLabel;
        private TextBox textBoxEmergencyPhone;
        private ComboBox comboBoxJobPosition;
        private Label JobPositionLabel;
        private Button AddEmployeeBtn;
        private Button ImportDataBtn;
        private Button UpdateDataBtn;
        private Button TerminateContract;
        private Label LblEmergencyContact;
        private DateTimePicker dtpYearOfEntry;
        private Label label1;
        private Button button1;
    }
}