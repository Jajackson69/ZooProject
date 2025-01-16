namespace Zoo_Bazaar
{
    partial class AnimalCaretakerForm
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
            BtnAddCaretaker = new Button();
            BtnDelete = new Button();
            dataGridViewCaretakers = new DataGridView();
            dataGridViewAnimals = new DataGridView();
            dataGridViewAnimalCaretakersRelation = new DataGridView();
            buttonSwitch = new Button();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCaretakers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAnimals).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAnimalCaretakersRelation).BeginInit();
            SuspendLayout();
            // 
            // BtnAddCaretaker
            // 
            BtnAddCaretaker.Font = new Font("Century Gothic", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnAddCaretaker.Location = new Point(945, 601);
            BtnAddCaretaker.Name = "BtnAddCaretaker";
            BtnAddCaretaker.Size = new Size(644, 151);
            BtnAddCaretaker.TabIndex = 2;
            BtnAddCaretaker.Text = "Add Caretaker-Animal Relation";
            BtnAddCaretaker.UseVisualStyleBackColor = true;
            BtnAddCaretaker.Click += BtnAddCaretaker_Click;
            // 
            // BtnDelete
            // 
            BtnDelete.Font = new Font("Century Gothic", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnDelete.Location = new Point(945, 792);
            BtnDelete.Name = "BtnDelete";
            BtnDelete.Size = new Size(644, 151);
            BtnDelete.TabIndex = 3;
            BtnDelete.Text = "Remove Relation";
            BtnDelete.UseVisualStyleBackColor = true;
            BtnDelete.Click += BtnDelete_Click;
            // 
            // dataGridViewCaretakers
            // 
            dataGridViewCaretakers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCaretakers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCaretakers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCaretakers.Location = new Point(36, 22);
            dataGridViewCaretakers.Name = "dataGridViewCaretakers";
            dataGridViewCaretakers.RowHeadersWidth = 82;
            dataGridViewCaretakers.Size = new Size(1194, 531);
            dataGridViewCaretakers.TabIndex = 5;
            // 
            // dataGridViewAnimals
            // 
            dataGridViewAnimals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAnimals.Location = new Point(1302, 22);
            dataGridViewAnimals.Name = "dataGridViewAnimals";
            dataGridViewAnimals.RowHeadersWidth = 82;
            dataGridViewAnimals.Size = new Size(1379, 531);
            dataGridViewAnimals.TabIndex = 6;
            // 
            // dataGridViewAnimalCaretakersRelation
            // 
            dataGridViewAnimalCaretakersRelation.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewAnimalCaretakersRelation.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewAnimalCaretakersRelation.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAnimalCaretakersRelation.Location = new Point(391, 1119);
            dataGridViewAnimalCaretakersRelation.Name = "dataGridViewAnimalCaretakersRelation";
            dataGridViewAnimalCaretakersRelation.RowHeadersWidth = 82;
            dataGridViewAnimalCaretakersRelation.Size = new Size(1805, 531);
            dataGridViewAnimalCaretakersRelation.TabIndex = 7;
            // 
            // buttonSwitch
            // 
            buttonSwitch.Font = new Font("Segoe UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonSwitch.Location = new Point(281, 947);
            buttonSwitch.Name = "buttonSwitch";
            buttonSwitch.Size = new Size(531, 140);
            buttonSwitch.TabIndex = 9;
            buttonSwitch.Text = "Switch to Deleted Relationships table";
            buttonSwitch.UseVisualStyleBackColor = true;
            buttonSwitch.Click += buttonSwitch_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(104, 601);
            label1.Name = "label1";
            label1.Size = new Size(250, 65);
            label1.TabIndex = 10;
            label1.Text = "Caretakers";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(2318, 601);
            label2.Name = "label2";
            label2.Size = new Size(195, 65);
            label2.TabIndex = 11;
            label2.Text = "Animals";
            // 
            // AnimalCaretakerForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(2781, 1680);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonSwitch);
            Controls.Add(dataGridViewAnimalCaretakersRelation);
            Controls.Add(dataGridViewAnimals);
            Controls.Add(dataGridViewCaretakers);
            Controls.Add(BtnDelete);
            Controls.Add(BtnAddCaretaker);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AnimalCaretakerForm";
            Text = "AnimalCaretakerForm";
            Load += AnimalCaretakerForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewCaretakers).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAnimals).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAnimalCaretakersRelation).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button BtnAddCaretaker;
        private Button BtnDelete;
        private DataGridView dataGridViewCaretakers;
        private DataGridView dataGridViewAnimals;
        private DataGridView dataGridViewAnimalCaretakersRelation;
        private Button buttonSwitch;
        private Label label1;
        private Label label2;
    }
}