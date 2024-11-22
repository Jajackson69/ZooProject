namespace Zoo_Bazaar
{
    partial class Salary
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
            dataGridView1 = new DataGridView();
            EmployeesLabel = new Label();
            label2 = new Label();
            dateTimePicker2 = new DateTimePicker();
            label1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            ButtonClear = new Button();
            ButtonTerminate = new Button();
            ButtonUpdate = new Button();
            ButtonAddContract = new Button();
            textBoxSalary = new TextBox();
            SalaryLabel = new Label();
            textBoxPosition = new TextBox();
            PositionLabel = new Label();
            textBoxName = new TextBox();
            FullNameLabel = new Label();
            textBoxID = new TextBox();
            EmployeeID = new Label();
            panel2 = new Panel();
            dataGridViewContracts = new DataGridView();
            panel1 = new Panel();
            comboBoxContractType = new ComboBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewContracts).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 60);
            dataGridView1.Margin = new Padding(2, 1, 2, 1);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(865, 202);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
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
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(9, 386);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(79, 19);
            label2.TabIndex = 32;
            label2.Text = "End Date:";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.AllowDrop = true;
            dateTimePicker2.ImeMode = ImeMode.NoControl;
            dateTimePicker2.Location = new Point(9, 406);
            dateTimePicker2.Margin = new Padding(2, 1, 2, 1);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(264, 23);
            dateTimePicker2.TabIndex = 31;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(9, 336);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(85, 19);
            label1.TabIndex = 30;
            label1.Text = "Start Date:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.AllowDrop = true;
            dateTimePicker1.ImeMode = ImeMode.NoControl;
            dateTimePicker1.Location = new Point(9, 356);
            dateTimePicker1.Margin = new Padding(2, 1, 2, 1);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(264, 23);
            dateTimePicker1.TabIndex = 29;
            // 
            // ButtonClear
            // 
            ButtonClear.BackColor = Color.DeepSkyBlue;
            ButtonClear.Cursor = Cursors.Hand;
            ButtonClear.Font = new Font("Tahoma", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ButtonClear.ForeColor = Color.White;
            ButtonClear.Location = new Point(9, 522);
            ButtonClear.Margin = new Padding(2, 1, 2, 1);
            ButtonClear.Name = "ButtonClear";
            ButtonClear.Size = new Size(115, 52);
            ButtonClear.TabIndex = 28;
            ButtonClear.Text = "Clear";
            ButtonClear.UseVisualStyleBackColor = false;
            ButtonClear.Click += ButtonClear_Click_1;
            // 
            // ButtonTerminate
            // 
            ButtonTerminate.BackColor = Color.DeepSkyBlue;
            ButtonTerminate.Cursor = Cursors.Hand;
            ButtonTerminate.Font = new Font("Tahoma", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ButtonTerminate.ForeColor = Color.White;
            ButtonTerminate.Location = new Point(156, 522);
            ButtonTerminate.Margin = new Padding(2, 1, 2, 1);
            ButtonTerminate.Name = "ButtonTerminate";
            ButtonTerminate.Size = new Size(115, 52);
            ButtonTerminate.TabIndex = 27;
            ButtonTerminate.Text = "Terminate";
            ButtonTerminate.UseVisualStyleBackColor = false;
            ButtonTerminate.Click += ButtonTerminate_Click;
            // 
            // ButtonUpdate
            // 
            ButtonUpdate.BackColor = Color.DeepSkyBlue;
            ButtonUpdate.Cursor = Cursors.Hand;
            ButtonUpdate.Font = new Font("Tahoma", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ButtonUpdate.ForeColor = Color.White;
            ButtonUpdate.Location = new Point(156, 449);
            ButtonUpdate.Margin = new Padding(2, 1, 2, 1);
            ButtonUpdate.Name = "ButtonUpdate";
            ButtonUpdate.Size = new Size(115, 52);
            ButtonUpdate.TabIndex = 26;
            ButtonUpdate.Text = "Update";
            ButtonUpdate.UseVisualStyleBackColor = false;
            ButtonUpdate.Click += ButtonUpdate_Click;
            // 
            // ButtonAddContract
            // 
            ButtonAddContract.BackColor = Color.DeepSkyBlue;
            ButtonAddContract.Cursor = Cursors.Hand;
            ButtonAddContract.Font = new Font("Tahoma", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ButtonAddContract.ForeColor = Color.White;
            ButtonAddContract.Location = new Point(9, 449);
            ButtonAddContract.Margin = new Padding(2, 1, 2, 1);
            ButtonAddContract.Name = "ButtonAddContract";
            ButtonAddContract.Size = new Size(115, 52);
            ButtonAddContract.TabIndex = 25;
            ButtonAddContract.Text = "Add Contract";
            ButtonAddContract.UseVisualStyleBackColor = false;
            ButtonAddContract.Click += ButtonAddContract_Click_1;
            // 
            // textBoxSalary
            // 
            textBoxSalary.Location = new Point(10, 284);
            textBoxSalary.Margin = new Padding(2, 1, 2, 1);
            textBoxSalary.Multiline = true;
            textBoxSalary.Name = "textBoxSalary";
            textBoxSalary.Size = new Size(265, 32);
            textBoxSalary.TabIndex = 10;
            // 
            // SalaryLabel
            // 
            SalaryLabel.AutoSize = true;
            SalaryLabel.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SalaryLabel.Location = new Point(8, 264);
            SalaryLabel.Margin = new Padding(2, 0, 2, 0);
            SalaryLabel.Name = "SalaryLabel";
            SalaryLabel.Size = new Size(108, 19);
            SalaryLabel.TabIndex = 9;
            SalaryLabel.Text = "Salary/Month:";
            // 
            // textBoxPosition
            // 
            textBoxPosition.Location = new Point(-1, 162);
            textBoxPosition.Margin = new Padding(2, 1, 2, 1);
            textBoxPosition.Multiline = true;
            textBoxPosition.Name = "textBoxPosition";
            textBoxPosition.Size = new Size(265, 32);
            textBoxPosition.TabIndex = 8;
            // 
            // PositionLabel
            // 
            PositionLabel.AutoSize = true;
            PositionLabel.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PositionLabel.Location = new Point(2, 133);
            PositionLabel.Margin = new Padding(2, 0, 2, 0);
            PositionLabel.Name = "PositionLabel";
            PositionLabel.Size = new Size(71, 19);
            PositionLabel.TabIndex = 7;
            PositionLabel.Text = "Position:";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(2, 89);
            textBoxName.Margin = new Padding(2, 1, 2, 1);
            textBoxName.Multiline = true;
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(265, 32);
            textBoxName.TabIndex = 6;
            // 
            // FullNameLabel
            // 
            FullNameLabel.AutoSize = true;
            FullNameLabel.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FullNameLabel.Location = new Point(2, 69);
            FullNameLabel.Margin = new Padding(2, 0, 2, 0);
            FullNameLabel.Name = "FullNameLabel";
            FullNameLabel.Size = new Size(86, 19);
            FullNameLabel.TabIndex = 5;
            FullNameLabel.Text = "Full Name:";
            // 
            // textBoxID
            // 
            textBoxID.Location = new Point(6, 32);
            textBoxID.Margin = new Padding(2, 1, 2, 1);
            textBoxID.Multiline = true;
            textBoxID.Name = "textBoxID";
            textBoxID.Size = new Size(265, 32);
            textBoxID.TabIndex = 4;
            // 
            // EmployeeID
            // 
            EmployeeID.AutoSize = true;
            EmployeeID.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EmployeeID.Location = new Point(9, 9);
            EmployeeID.Margin = new Padding(2, 0, 2, 0);
            EmployeeID.Name = "EmployeeID";
            EmployeeID.Size = new Size(106, 19);
            EmployeeID.TabIndex = 3;
            EmployeeID.Text = "Employee ID:";
            // 
            // panel2
            // 
            panel2.Controls.Add(dataGridViewContracts);
            panel2.Controls.Add(dataGridView1);
            panel2.Controls.Add(EmployeesLabel);
            panel2.Location = new Point(320, 10);
            panel2.Margin = new Padding(2, 1, 2, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(877, 610);
            panel2.TabIndex = 3;
            // 
            // dataGridViewContracts
            // 
            dataGridViewContracts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewContracts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewContracts.Location = new Point(0, 264);
            dataGridViewContracts.Margin = new Padding(2, 1, 2, 1);
            dataGridViewContracts.Name = "dataGridViewContracts";
            dataGridViewContracts.RowHeadersWidth = 82;
            dataGridViewContracts.ScrollBars = ScrollBars.Horizontal;
            dataGridViewContracts.Size = new Size(865, 202);
            dataGridViewContracts.TabIndex = 3;
            dataGridViewContracts.CellContentClick += dataGridViewContracts_CellContentClick;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(comboBoxContractType);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(dateTimePicker2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(ButtonClear);
            panel1.Controls.Add(ButtonTerminate);
            panel1.Controls.Add(ButtonUpdate);
            panel1.Controls.Add(ButtonAddContract);
            panel1.Controls.Add(textBoxSalary);
            panel1.Controls.Add(SalaryLabel);
            panel1.Controls.Add(textBoxPosition);
            panel1.Controls.Add(PositionLabel);
            panel1.Controls.Add(textBoxName);
            panel1.Controls.Add(FullNameLabel);
            panel1.Controls.Add(textBoxID);
            panel1.Controls.Add(EmployeeID);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(291, 602);
            panel1.TabIndex = 2;
            // 
            // comboBoxContractType
            // 
            comboBoxContractType.FormattingEnabled = true;
            comboBoxContractType.Items.AddRange(new object[] { "FullTime", "PartTime" });
            comboBoxContractType.Location = new Point(8, 233);
            comboBoxContractType.Name = "comboBoxContractType";
            comboBoxContractType.Size = new Size(243, 23);
            comboBoxContractType.TabIndex = 35;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(10, 211);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(114, 19);
            label3.TabIndex = 34;
            label3.Text = "Contract Type:";
            // 
            // Salary
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1212, 602);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Salary";
            Text = "Salary";
            Load += Salary_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewContracts).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Label EmployeesLabel;
        private Label label2;
        private DateTimePicker dateTimePicker2;
        private Label label1;
        private DateTimePicker dateTimePicker1;
        private Button ButtonClear;
        private Button ButtonTerminate;
        private Button ButtonUpdate;
        private Button ButtonAddContract;
        private TextBox textBoxSalary;
        private Label SalaryLabel;
        private TextBox textBoxPosition;
        private Label PositionLabel;
        private TextBox textBoxName;
        private Label FullNameLabel;
        private TextBox textBoxID;
        private Label EmployeeID;
        private Panel panel2;
        private Panel panel1;
        private Label label3;
        private DataGridView dataGridViewContracts;
        private ComboBox comboBoxContractType;
    }
}