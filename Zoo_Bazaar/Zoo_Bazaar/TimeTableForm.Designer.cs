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
            textBoxTaskDescription = new TextBox();
            label5 = new Label();
            buttonDeleteTime = new Button();
            buttonUpdateTime = new Button();
            buttonAddTime = new Button();
            comboBoxDaysOfWeek = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            dateTimePickerEnd = new DateTimePicker();
            label1 = new Label();
            dateTimePickerStart = new DateTimePicker();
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
            panel1.Controls.Add(textBoxTaskDescription);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(buttonDeleteTime);
            panel1.Controls.Add(buttonUpdateTime);
            panel1.Controls.Add(buttonAddTime);
            panel1.Controls.Add(comboBoxDaysOfWeek);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(dateTimePickerEnd);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(dateTimePickerStart);
            panel1.Controls.Add(ButtonClear);
            panel1.Controls.Add(textBoxEmployeeName);
            panel1.Controls.Add(EmployeeID);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(291, 584);
            panel1.TabIndex = 4;
            // 
            // textBoxTaskDescription
            // 
            textBoxTaskDescription.Location = new Point(5, 180);
            textBoxTaskDescription.Margin = new Padding(2, 1, 2, 1);
            textBoxTaskDescription.Multiline = true;
            textBoxTaskDescription.Name = "textBoxTaskDescription";
            textBoxTaskDescription.Size = new Size(265, 32);
            textBoxTaskDescription.TabIndex = 39;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(2, 147);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(132, 19);
            label5.TabIndex = 38;
            label5.Text = "Task Description:";
            // 
            // buttonDeleteTime
            // 
            buttonDeleteTime.BackColor = Color.DeepSkyBlue;
            buttonDeleteTime.Cursor = Cursors.Hand;
            buttonDeleteTime.Font = new Font("Tahoma", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDeleteTime.ForeColor = Color.White;
            buttonDeleteTime.Location = new Point(155, 476);
            buttonDeleteTime.Margin = new Padding(2, 1, 2, 1);
            buttonDeleteTime.Name = "buttonDeleteTime";
            buttonDeleteTime.Size = new Size(115, 52);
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
            buttonUpdateTime.Location = new Point(155, 404);
            buttonUpdateTime.Margin = new Padding(2, 1, 2, 1);
            buttonUpdateTime.Name = "buttonUpdateTime";
            buttonUpdateTime.Size = new Size(115, 52);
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
            buttonAddTime.Location = new Point(10, 404);
            buttonAddTime.Margin = new Padding(2, 1, 2, 1);
            buttonAddTime.Name = "buttonAddTime";
            buttonAddTime.Size = new Size(115, 52);
            buttonAddTime.TabIndex = 35;
            buttonAddTime.Text = "Add Time";
            buttonAddTime.UseVisualStyleBackColor = false;
            buttonAddTime.Click += buttonAddTime_Click;
            // 
            // comboBoxDaysOfWeek
            // 
            comboBoxDaysOfWeek.FormattingEnabled = true;
            comboBoxDaysOfWeek.Items.AddRange(new object[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" });
            comboBoxDaysOfWeek.Location = new Point(6, 106);
            comboBoxDaysOfWeek.Name = "comboBoxDaysOfWeek";
            comboBoxDaysOfWeek.Size = new Size(220, 23);
            comboBoxDaysOfWeek.TabIndex = 34;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(9, 84);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(92, 19);
            label3.TabIndex = 33;
            label3.Text = "Week Days:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(10, 315);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(83, 19);
            label2.TabIndex = 32;
            label2.Text = "End Time:";
            // 
            // dateTimePickerEnd
            // 
            dateTimePickerEnd.AllowDrop = true;
            dateTimePickerEnd.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTimePickerEnd.Format = DateTimePickerFormat.Time;
            dateTimePickerEnd.ImeMode = ImeMode.NoControl;
            dateTimePickerEnd.Location = new Point(6, 344);
            dateTimePickerEnd.Margin = new Padding(2, 1, 2, 1);
            dateTimePickerEnd.Name = "dateTimePickerEnd";
            dateTimePickerEnd.Size = new Size(264, 25);
            dateTimePickerEnd.TabIndex = 31;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(9, 223);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(89, 19);
            label1.TabIndex = 30;
            label1.Text = "Start Time:";
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.AllowDrop = true;
            dateTimePickerStart.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTimePickerStart.Format = DateTimePickerFormat.Time;
            dateTimePickerStart.ImeMode = ImeMode.NoControl;
            dateTimePickerStart.Location = new Point(9, 255);
            dateTimePickerStart.Margin = new Padding(2, 1, 2, 1);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.Size = new Size(264, 25);
            dateTimePickerStart.TabIndex = 29;
            dateTimePickerStart.Value = new DateTime(2024, 11, 15, 8, 46, 48, 0);
            // 
            // ButtonClear
            // 
            ButtonClear.BackColor = Color.DeepSkyBlue;
            ButtonClear.Cursor = Cursors.Hand;
            ButtonClear.Font = new Font("Tahoma", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ButtonClear.ForeColor = Color.White;
            ButtonClear.Location = new Point(9, 476);
            ButtonClear.Margin = new Padding(2, 1, 2, 1);
            ButtonClear.Name = "ButtonClear";
            ButtonClear.Size = new Size(115, 52);
            ButtonClear.TabIndex = 28;
            ButtonClear.Text = "Clear";
            ButtonClear.UseVisualStyleBackColor = false;
            ButtonClear.Click += ButtonClear_Click;
            // 
            // textBoxEmployeeName
            // 
            textBoxEmployeeName.Location = new Point(6, 32);
            textBoxEmployeeName.Margin = new Padding(2, 1, 2, 1);
            textBoxEmployeeName.Multiline = true;
            textBoxEmployeeName.Name = "textBoxEmployeeName";
            textBoxEmployeeName.Size = new Size(265, 32);
            textBoxEmployeeName.TabIndex = 4;
            // 
            // EmployeeID
            // 
            EmployeeID.AutoSize = true;
            EmployeeID.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EmployeeID.Location = new Point(9, 9);
            EmployeeID.Margin = new Padding(2, 0, 2, 0);
            EmployeeID.Name = "EmployeeID";
            EmployeeID.Size = new Size(130, 19);
            EmployeeID.TabIndex = 3;
            EmployeeID.Text = "Employee Name:";
            // 
            // dataGridViewTimeTable
            // 
            dataGridViewTimeTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewTimeTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTimeTable.Location = new Point(0, 335);
            dataGridViewTimeTable.Margin = new Padding(2, 1, 2, 1);
            dataGridViewTimeTable.Name = "dataGridViewTimeTable";
            dataGridViewTimeTable.RowHeadersWidth = 82;
            dataGridViewTimeTable.ScrollBars = ScrollBars.Horizontal;
            dataGridViewTimeTable.Size = new Size(865, 233);
            dataGridViewTimeTable.TabIndex = 3;
            dataGridViewTimeTable.SelectionChanged += dataGridViewTimeTable_SelectionChanged;
            // 
            // panel2
            // 
            panel2.Controls.Add(label4);
            panel2.Controls.Add(dataGridViewTimeTable);
            panel2.Controls.Add(dataGridViewEmployees);
            panel2.Controls.Add(EmployeesLabel);
            panel2.Location = new Point(332, -8);
            panel2.Margin = new Padding(2, 1, 2, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(877, 610);
            panel2.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(11, 289);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(115, 23);
            label4.TabIndex = 4;
            label4.Text = "Time Table";
            // 
            // dataGridViewEmployees
            // 
            dataGridViewEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEmployees.Location = new Point(0, 60);
            dataGridViewEmployees.Margin = new Padding(2, 1, 2, 1);
            dataGridViewEmployees.Name = "dataGridViewEmployees";
            dataGridViewEmployees.RowHeadersWidth = 82;
            dataGridViewEmployees.Size = new Size(865, 218);
            dataGridViewEmployees.TabIndex = 2;
            dataGridViewEmployees.CellContentClick += dataGridViewEmployees_SelectionChanged;
            // 
            // EmployeesLabel
            // 
            EmployeesLabel.AutoSize = true;
            EmployeesLabel.Font = new Font("Tahoma", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EmployeesLabel.Location = new Point(42, 19);
            EmployeesLabel.Margin = new Padding(2, 0, 2, 0);
            EmployeesLabel.Name = "EmployeesLabel";
            EmployeesLabel.Size = new Size(113, 23);
            EmployeesLabel.TabIndex = 0;
            EmployeesLabel.Text = "Employees";
            // 
            // TimeTable
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1220, 584);
            Controls.Add(panel1);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "TimeTable";
            Text = "TimeTable";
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
        private Label label2;
        private DateTimePicker dateTimePickerEnd;
        private Label label1;
        private DateTimePicker dateTimePickerStart;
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
    }
}