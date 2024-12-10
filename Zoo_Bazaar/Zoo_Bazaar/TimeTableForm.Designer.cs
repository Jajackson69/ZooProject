namespace Zoo_Bazaar
{
    partial class TimeTableForm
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
            panel1 = new Panel();
            comboBoxShiftTime = new ComboBox();
            textBoxTaskDescription = new TextBox();
            label5 = new Label();
            buttonDeleteTime = new Button();
            buttonUpdateTime = new Button();
            buttonAddTime = new Button();
            comboBoxDaysOfWeek = new ComboBox();
            label3 = new Label();
            label1 = new Label();
            ButtonClear = new Button();
            textBoxEmployeeName = new TextBox();
            EmployeeID = new Label();
            dataGridViewTimeTable = new DataGridView();
            panel2 = new Panel();
            label4 = new Label();
            dataGridViewEmployees = new DataGridView();
            EmployeesLabel = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTimeTable).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(comboBoxShiftTime);
            panel1.Controls.Add(textBoxTaskDescription);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(buttonDeleteTime);
            panel1.Controls.Add(buttonUpdateTime);
            panel1.Controls.Add(buttonAddTime);
            panel1.Controls.Add(comboBoxDaysOfWeek);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(ButtonClear);
            panel1.Controls.Add(textBoxEmployeeName);
            panel1.Controls.Add(EmployeeID);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 2, 4, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(539, 1246);
            panel1.TabIndex = 4;
            // 
            // comboBoxShiftTime
            // 
            comboBoxShiftTime.FormattingEnabled = true;
            comboBoxShiftTime.Items.AddRange(new object[] { "Morning ", "Evening " });
            comboBoxShiftTime.Location = new Point(20, 567);
            comboBoxShiftTime.Margin = new Padding(6, 6, 6, 6);
            comboBoxShiftTime.Name = "comboBoxShiftTime";
            comboBoxShiftTime.Size = new Size(453, 40);
            comboBoxShiftTime.TabIndex = 40;
            // 
            // textBoxTaskDescription
            // 
            textBoxTaskDescription.Location = new Point(9, 384);
            textBoxTaskDescription.Margin = new Padding(4, 2, 4, 2);
            textBoxTaskDescription.Multiline = true;
            textBoxTaskDescription.Name = "textBoxTaskDescription";
            textBoxTaskDescription.Size = new Size(489, 64);
            textBoxTaskDescription.TabIndex = 39;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(4, 314);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(262, 39);
            label5.TabIndex = 38;
            label5.Text = "Task Description:";
            // 
            // buttonDeleteTime
            // 
            buttonDeleteTime.BackColor = Color.DeepSkyBlue;
            buttonDeleteTime.Cursor = Cursors.Hand;
            buttonDeleteTime.Font = new Font("Tahoma", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDeleteTime.ForeColor = Color.White;
            buttonDeleteTime.Location = new Point(290, 1015);
            buttonDeleteTime.Margin = new Padding(4, 2, 4, 2);
            buttonDeleteTime.Name = "buttonDeleteTime";
            buttonDeleteTime.Size = new Size(214, 111);
            buttonDeleteTime.TabIndex = 37;
            buttonDeleteTime.Text = "Delete Time";
            buttonDeleteTime.UseVisualStyleBackColor = false;
            buttonDeleteTime.Click += buttonDeleteTime_Click;
            // 
            // buttonUpdateTime
            // 
            buttonUpdateTime.BackColor = Color.DeepSkyBlue;
            buttonUpdateTime.Cursor = Cursors.Hand;
            buttonUpdateTime.Font = new Font("Tahoma", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonUpdateTime.ForeColor = Color.White;
            buttonUpdateTime.Location = new Point(288, 862);
            buttonUpdateTime.Margin = new Padding(4, 2, 4, 2);
            buttonUpdateTime.Name = "buttonUpdateTime";
            buttonUpdateTime.Size = new Size(214, 111);
            buttonUpdateTime.TabIndex = 36;
            buttonUpdateTime.Text = "Update Time";
            buttonUpdateTime.UseVisualStyleBackColor = false;
            buttonUpdateTime.Click += buttonUpdateTime_Click;
            // 
            // buttonAddTime
            // 
            buttonAddTime.BackColor = Color.DeepSkyBlue;
            buttonAddTime.Cursor = Cursors.Hand;
            buttonAddTime.Font = new Font("Tahoma", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAddTime.ForeColor = Color.White;
            buttonAddTime.Location = new Point(19, 862);
            buttonAddTime.Margin = new Padding(4, 2, 4, 2);
            buttonAddTime.Name = "buttonAddTime";
            buttonAddTime.Size = new Size(214, 111);
            buttonAddTime.TabIndex = 35;
            buttonAddTime.Text = "Add Time";
            buttonAddTime.UseVisualStyleBackColor = false;
            buttonAddTime.Click += buttonAddTime_Click;
            // 
            // comboBoxDaysOfWeek
            // 
            comboBoxDaysOfWeek.FormattingEnabled = true;
            comboBoxDaysOfWeek.Items.AddRange(new object[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" });
            comboBoxDaysOfWeek.Location = new Point(11, 226);
            comboBoxDaysOfWeek.Margin = new Padding(6, 6, 6, 6);
            comboBoxDaysOfWeek.Name = "comboBoxDaysOfWeek";
            comboBoxDaysOfWeek.Size = new Size(405, 40);
            comboBoxDaysOfWeek.TabIndex = 34;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(17, 179);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(186, 39);
            label3.TabIndex = 33;
            label3.Text = "Week Days:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(20, 501);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(187, 39);
            label1.TabIndex = 30;
            label1.Text = "Schift Time:";
            // 
            // ButtonClear
            // 
            ButtonClear.BackColor = Color.DeepSkyBlue;
            ButtonClear.Cursor = Cursors.Hand;
            ButtonClear.Font = new Font("Tahoma", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ButtonClear.ForeColor = Color.White;
            ButtonClear.Location = new Point(17, 1015);
            ButtonClear.Margin = new Padding(4, 2, 4, 2);
            ButtonClear.Name = "ButtonClear";
            ButtonClear.Size = new Size(214, 111);
            ButtonClear.TabIndex = 28;
            ButtonClear.Text = "Clear";
            ButtonClear.UseVisualStyleBackColor = false;
            ButtonClear.Click += ButtonClear_Click;
            // 
            // textBoxEmployeeName
            // 
            textBoxEmployeeName.Location = new Point(11, 68);
            textBoxEmployeeName.Margin = new Padding(4, 2, 4, 2);
            textBoxEmployeeName.Multiline = true;
            textBoxEmployeeName.Name = "textBoxEmployeeName";
            textBoxEmployeeName.Size = new Size(489, 64);
            textBoxEmployeeName.TabIndex = 4;
            // 
            // EmployeeID
            // 
            EmployeeID.AutoSize = true;
            EmployeeID.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EmployeeID.Location = new Point(17, 19);
            EmployeeID.Margin = new Padding(4, 0, 4, 0);
            EmployeeID.Name = "EmployeeID";
            EmployeeID.Size = new Size(257, 39);
            EmployeeID.TabIndex = 3;
            EmployeeID.Text = "Employee Name:";
            // 
            // dataGridViewTimeTable
            // 
            dataGridViewTimeTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewTimeTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTimeTable.Location = new Point(0, 715);
            dataGridViewTimeTable.Margin = new Padding(4, 2, 4, 2);
            dataGridViewTimeTable.Name = "dataGridViewTimeTable";
            dataGridViewTimeTable.RowHeadersWidth = 82;
            dataGridViewTimeTable.ScrollBars = ScrollBars.Horizontal;
            dataGridViewTimeTable.Size = new Size(1606, 497);
            dataGridViewTimeTable.TabIndex = 3;
            dataGridViewTimeTable.SelectionChanged += dataGridViewTimeTable_SelectionChanged;
            // 
            // panel2
            // 
            panel2.Controls.Add(label4);
            panel2.Controls.Add(dataGridViewTimeTable);
            panel2.Controls.Add(dataGridViewEmployees);
            panel2.Controls.Add(EmployeesLabel);
            panel2.Location = new Point(617, -17);
            panel2.Margin = new Padding(4, 2, 4, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(1629, 1301);
            panel2.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(20, 617);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(223, 45);
            label4.TabIndex = 4;
            label4.Text = "Time Table";
            // 
            // dataGridViewEmployees
            // 
            dataGridViewEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEmployees.Location = new Point(0, 128);
            dataGridViewEmployees.Margin = new Padding(4, 2, 4, 2);
            dataGridViewEmployees.Name = "dataGridViewEmployees";
            dataGridViewEmployees.RowHeadersWidth = 82;
            dataGridViewEmployees.Size = new Size(1606, 465);
            dataGridViewEmployees.TabIndex = 2;
            dataGridViewEmployees.CellContentClick += dataGridViewEmployees_SelectionChanged;
            // 
            // EmployeesLabel
            // 
            EmployeesLabel.AutoSize = true;
            EmployeesLabel.Font = new Font("Tahoma", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EmployeesLabel.Location = new Point(78, 41);
            EmployeesLabel.Margin = new Padding(4, 0, 4, 0);
            EmployeesLabel.Name = "EmployeesLabel";
            EmployeesLabel.Size = new Size(219, 45);
            EmployeesLabel.TabIndex = 0;
            EmployeesLabel.Text = "Employees";
            // 
            // TimeTableForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2266, 1246);
            Controls.Add(panel1);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(6, 6, 6, 6);
            Name = "TimeTableForm";
            Text = "TimeTable";
            Load += TimeTableForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTimeTable).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBoxContractType;
        private Panel panel1;
        private Label label1;
        private Button ButtonClear;
        private Button ButtonTerminate;
        private Button ButtonUpdate;
        private Button ButtonAddSalary;
        private TextBox textBoxSalary;
        private Label SalaryLabel;
        private TextBox textBoxPosition;
        private Label PositionLabel;
        private TextBox textBoxName;
        private Label FullNameLabel;
        private TextBox textBoxEmployeeName;
        private Label EmployeeID;
        private DataGridView dataGridViewTimeTable;
        private Panel panel2;
        private Label label4;
        private DataGridView dataGridViewEmployees;
        private Label EmployeesLabel;
        private ComboBox comboBoxDaysOfWeek;
        private Label label3;
        private Button buttonDeleteTime;
        private Button buttonUpdateTime;
        private Button buttonAddTime;
        private TextBox textBoxTaskDescription;
        private Label label5;
        private ComboBox comboBoxShiftTime;
    }
}