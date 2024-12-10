namespace Zoo_Bazaar
{
    partial class TicketsForm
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
            EmployeesLabel = new Label();
            textBoxRefundReason = new TextBox();
            label5 = new Label();
            buttonRefundsTickets = new Button();
            label4 = new Label();
            panel2 = new Panel();
            dataGridViewRefunds = new DataGridView();
            dataGridViewTickets = new DataGridView();
            textBoxEmployeeID = new TextBox();
            TicketIDTextbox = new Label();
            ButtonClear = new Button();
            panel1 = new Panel();
            radioButtonMonth = new RadioButton();
            label1 = new Label();
            radioButtonTotal = new RadioButton();
            radioButton3Months = new RadioButton();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRefunds).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTickets).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // EmployeesLabel
            // 
            EmployeesLabel.AutoSize = true;
            EmployeesLabel.Font = new Font("Tahoma", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EmployeesLabel.Location = new Point(2, 9);
            EmployeesLabel.Margin = new Padding(2, 0, 2, 0);
            EmployeesLabel.Name = "EmployeesLabel";
            EmployeesLabel.Size = new Size(78, 23);
            EmployeesLabel.TabIndex = 0;
            EmployeesLabel.Text = "Tickets";
            // 
            // textBoxRefundReason
            // 
            textBoxRefundReason.Location = new Point(5, 180);
            textBoxRefundReason.Margin = new Padding(2, 1, 2, 1);
            textBoxRefundReason.Multiline = true;
            textBoxRefundReason.Name = "textBoxRefundReason";
            textBoxRefundReason.Size = new Size(265, 32);
            textBoxRefundReason.TabIndex = 39;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(2, 147);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(121, 19);
            label5.TabIndex = 38;
            label5.Text = "Refund Reason:";
            // 
            // buttonRefundsTickets
            // 
            buttonRefundsTickets.BackColor = Color.DeepSkyBlue;
            buttonRefundsTickets.Cursor = Cursors.Hand;
            buttonRefundsTickets.Font = new Font("Tahoma", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRefundsTickets.ForeColor = Color.White;
            buttonRefundsTickets.Location = new Point(110, 404);
            buttonRefundsTickets.Margin = new Padding(2, 1, 2, 1);
            buttonRefundsTickets.Name = "buttonRefundsTickets";
            buttonRefundsTickets.Size = new Size(97, 52);
            buttonRefundsTickets.TabIndex = 37;
            buttonRefundsTickets.Text = "Refund Ticket";
            buttonRefundsTickets.UseVisualStyleBackColor = false;
            buttonRefundsTickets.Click += buttonRefundsTickets_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(0, 190);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(88, 23);
            label4.TabIndex = 4;
            label4.Text = "Refunds";
            label4.Click += label4_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(label4);
            panel2.Controls.Add(dataGridViewRefunds);
            panel2.Controls.Add(dataGridViewTickets);
            panel2.Controls.Add(EmployeesLabel);
            panel2.Location = new Point(214, 0);
            panel2.Margin = new Padding(2, 1, 2, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(841, 366);
            panel2.TabIndex = 7;
            panel2.Paint += panel2_Paint;
            // 
            // dataGridViewRefunds
            // 
            dataGridViewRefunds.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewRefunds.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRefunds.Location = new Point(0, 214);
            dataGridViewRefunds.Margin = new Padding(2, 1, 2, 1);
            dataGridViewRefunds.Name = "dataGridViewRefunds";
            dataGridViewRefunds.RowHeadersWidth = 82;
            dataGridViewRefunds.ScrollBars = ScrollBars.Horizontal;
            dataGridViewRefunds.Size = new Size(841, 144);
            dataGridViewRefunds.TabIndex = 3;
            // 
            // dataGridViewTickets
            // 
            dataGridViewTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTickets.Location = new Point(5, 33);
            dataGridViewTickets.Margin = new Padding(2, 1, 2, 1);
            dataGridViewTickets.Name = "dataGridViewTickets";
            dataGridViewTickets.RowHeadersWidth = 82;
            dataGridViewTickets.Size = new Size(834, 156);
            dataGridViewTickets.TabIndex = 2;
            dataGridViewTickets.CellContentClick += dataGridViewTickets_SellectionChanged;
            // 
            // textBoxEmployeeID
            // 
            textBoxEmployeeID.Location = new Point(1, 76);
            textBoxEmployeeID.Margin = new Padding(2, 1, 2, 1);
            textBoxEmployeeID.Multiline = true;
            textBoxEmployeeID.Name = "textBoxEmployeeID";
            textBoxEmployeeID.Size = new Size(265, 32);
            textBoxEmployeeID.TabIndex = 4;
            // 
            // TicketIDTextbox
            // 
            TicketIDTextbox.AutoSize = true;
            TicketIDTextbox.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TicketIDTextbox.Location = new Point(10, 50);
            TicketIDTextbox.Margin = new Padding(2, 0, 2, 0);
            TicketIDTextbox.Name = "TicketIDTextbox";
            TicketIDTextbox.Size = new Size(84, 19);
            TicketIDTextbox.TabIndex = 3;
            TicketIDTextbox.Text = "Ticket ID :";
            // 
            // ButtonClear
            // 
            ButtonClear.BackColor = Color.DeepSkyBlue;
            ButtonClear.Cursor = Cursors.Hand;
            ButtonClear.Font = new Font("Tahoma", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ButtonClear.ForeColor = Color.White;
            ButtonClear.Location = new Point(5, 404);
            ButtonClear.Margin = new Padding(2, 1, 2, 1);
            ButtonClear.Name = "ButtonClear";
            ButtonClear.Size = new Size(84, 52);
            ButtonClear.TabIndex = 28;
            ButtonClear.Text = "Clear";
            ButtonClear.UseVisualStyleBackColor = false;
            ButtonClear.Click += ButtonClear_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(radioButton3Months);
            panel1.Controls.Add(radioButtonTotal);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(radioButtonMonth);
            panel1.Controls.Add(textBoxRefundReason);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(ButtonClear);
            panel1.Controls.Add(buttonRefundsTickets);
            panel1.Controls.Add(textBoxEmployeeID);
            panel1.Controls.Add(TicketIDTextbox);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(210, 722);
            panel1.TabIndex = 6;
            panel1.Paint += panel1_Paint;
            // 
            // radioButtonMonth
            // 
            radioButtonMonth.AutoSize = true;
            radioButtonMonth.Font = new Font("Verdana", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButtonMonth.Location = new Point(11, 270);
            radioButtonMonth.Name = "radioButtonMonth";
            radioButtonMonth.Size = new Size(70, 20);
            radioButtonMonth.TabIndex = 40;
            radioButtonMonth.TabStop = true;
            radioButtonMonth.Text = "Month";
            radioButtonMonth.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(5, 231);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(76, 19);
            label1.TabIndex = 41;
            label1.Text = "Statistics:";
            // 
            // radioButtonTotal
            // 
            radioButtonTotal.AutoSize = true;
            radioButtonTotal.Font = new Font("Verdana", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButtonTotal.Location = new Point(11, 307);
            radioButtonTotal.Name = "radioButtonTotal";
            radioButtonTotal.Size = new Size(61, 20);
            radioButtonTotal.TabIndex = 42;
            radioButtonTotal.TabStop = true;
            radioButtonTotal.Text = "Total";
            radioButtonTotal.UseVisualStyleBackColor = true;
            // 
            // radioButton3Months
            // 
            radioButton3Months.AutoSize = true;
            radioButton3Months.Font = new Font("Verdana", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButton3Months.Location = new Point(100, 270);
            radioButton3Months.Name = "radioButton3Months";
            radioButton3Months.Size = new Size(91, 20);
            radioButton3Months.TabIndex = 43;
            radioButton3Months.TabStop = true;
            radioButton3Months.Text = "3 Months";
            radioButton3Months.UseVisualStyleBackColor = true;
            // 
            // TicketsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1146, 722);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "TicketsForm";
            Text = "Tickets";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRefunds).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTickets).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label EmployeesLabel;
        private TextBox textBoxRefundReason;
        private Label label5;
        private Button buttonRefundsTickets;
        private ComboBox comboBoxDaysOfWeek;
        private Label label3;
        private Label label4;
        private Panel panel2;
        private DataGridView dataGridViewRefunds;
        private DataGridView dataGridViewTickets;
        private TextBox textBoxEmployeeID;
        private Label TicketIDTextbox;
        private Button ButtonClear;
        private Panel panel1;
        private RadioButton radioButton3Months;
        private RadioButton radioButtonTotal;
        private Label label1;
        private RadioButton radioButtonMonth;
    }
}