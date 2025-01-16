namespace Zoo_Bazaar
{
    partial class BreedingForm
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
            comboBox1 = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            dataGridViewFemale = new DataGridView();
            dataGridViewMale = new DataGridView();
            dataGridViewChild = new DataGridView();
            buttonBreed = new Button();
            label4 = new Label();
            buttonUnbreed = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFemale).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMale).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewChild).BeginInit();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Century Gothic", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(92, 105);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(378, 60);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(92, 52);
            label1.Name = "label1";
            label1.Size = new Size(144, 50);
            label1.TabIndex = 1;
            label1.Text = "Species";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F);
            label2.Location = new Point(810, 144);
            label2.Name = "label2";
            label2.Size = new Size(178, 65);
            label2.TabIndex = 4;
            label2.Text = "Female";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F);
            label3.Location = new Point(1844, 144);
            label3.Name = "label3";
            label3.Size = new Size(132, 65);
            label3.TabIndex = 5;
            label3.Text = "Male";
            // 
            // dataGridViewFemale
            // 
            dataGridViewFemale.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFemale.Location = new Point(92, 212);
            dataGridViewFemale.Name = "dataGridViewFemale";
            dataGridViewFemale.RowHeadersWidth = 82;
            dataGridViewFemale.Size = new Size(1243, 435);
            dataGridViewFemale.TabIndex = 6;
            // 
            // dataGridViewMale
            // 
            dataGridViewMale.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMale.Location = new Point(1466, 212);
            dataGridViewMale.Name = "dataGridViewMale";
            dataGridViewMale.RowHeadersWidth = 82;
            dataGridViewMale.Size = new Size(1311, 435);
            dataGridViewMale.TabIndex = 7;
            // 
            // dataGridViewChild
            // 
            dataGridViewChild.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewChild.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewChild.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewChild.Location = new Point(615, 908);
            dataGridViewChild.Name = "dataGridViewChild";
            dataGridViewChild.RowHeadersWidth = 82;
            dataGridViewChild.Size = new Size(1618, 417);
            dataGridViewChild.TabIndex = 9;
            // 
            // buttonBreed
            // 
            buttonBreed.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonBreed.Location = new Point(907, 698);
            buttonBreed.Name = "buttonBreed";
            buttonBreed.Size = new Size(428, 130);
            buttonBreed.TabIndex = 10;
            buttonBreed.Text = "Breed";
            buttonBreed.UseVisualStyleBackColor = true;
            buttonBreed.Click += buttonBreed_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(779, 9);
            label4.Name = "label4";
            label4.Size = new Size(1211, 59);
            label4.TabIndex = 11;
            label4.Text = "Animals above the age of 4 are considered being able to breed";
            // 
            // buttonUnbreed
            // 
            buttonUnbreed.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonUnbreed.Location = new Point(1466, 698);
            buttonUnbreed.Name = "buttonUnbreed";
            buttonUnbreed.Size = new Size(428, 130);
            buttonUnbreed.TabIndex = 12;
            buttonUnbreed.Text = "UnBreed";
            buttonUnbreed.UseVisualStyleBackColor = true;
            buttonUnbreed.Click += buttonUnbreed_Click;
            // 
            // BreedingForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2910, 1555);
            Controls.Add(buttonUnbreed);
            Controls.Add(label4);
            Controls.Add(buttonBreed);
            Controls.Add(dataGridViewChild);
            Controls.Add(dataGridViewMale);
            Controls.Add(dataGridViewFemale);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "BreedingForm";
            Text = "BreedingForm";
            ((System.ComponentModel.ISupportInitialize)dataGridViewFemale).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMale).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewChild).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private ComboBox comboBox1;
        private Label label2;
        private Label label3;
        private DataGridView dataGridViewChild;
        private DataGridView dataGridViewFemale;
        private DataGridView dataGridViewMale;
        private Button buttonBreed;
        private Label label4;
        private Button buttonUnbreed;
    }
}