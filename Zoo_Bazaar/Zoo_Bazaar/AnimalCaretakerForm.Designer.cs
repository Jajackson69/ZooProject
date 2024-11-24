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
            pictureBox1 = new PictureBox();
            buttonSwitch = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCaretakers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAnimals).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAnimalCaretakersRelation).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // BtnAddCaretaker
            // 
            BtnAddCaretaker.Location = new Point(1142, 599);
            BtnAddCaretaker.Name = "BtnAddCaretaker";
            BtnAddCaretaker.Size = new Size(268, 93);
            BtnAddCaretaker.TabIndex = 2;
            BtnAddCaretaker.Text = "Add Relation";
            BtnAddCaretaker.UseVisualStyleBackColor = true;
            BtnAddCaretaker.Click += BtnAddCaretaker_Click;
            // 
            // BtnDelete
            // 
            BtnDelete.Location = new Point(1142, 910);
            BtnDelete.Name = "BtnDelete";
            BtnDelete.Size = new Size(268, 93);
            BtnDelete.TabIndex = 3;
            BtnDelete.Text = "Delete Relation";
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
            dataGridViewAnimals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewAnimals.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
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
            dataGridViewAnimalCaretakersRelation.Location = new Point(83, 1111);
            dataGridViewAnimalCaretakersRelation.Name = "dataGridViewAnimalCaretakersRelation";
            dataGridViewAnimalCaretakersRelation.RowHeadersWidth = 82;
            dataGridViewAnimalCaretakersRelation.Size = new Size(1805, 531);
            dataGridViewAnimalCaretakersRelation.TabIndex = 7;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(2019, 1127);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(573, 326);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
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
            // AnimalCaretakerForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(2781, 1680);
            Controls.Add(buttonSwitch);
            Controls.Add(pictureBox1);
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
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button BtnAddCaretaker;
        private Button BtnDelete;
        private DataGridView dataGridViewCaretakers;
        private DataGridView dataGridViewAnimals;
        private DataGridView dataGridViewAnimalCaretakersRelation;
        private PictureBox pictureBox1;
        private Button buttonSwitch;
    }
}