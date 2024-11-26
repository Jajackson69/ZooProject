namespace Zoo_Bazaar
{
    partial class UpdateAnimal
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
            cbStatus = new ComboBox();
            cbLocation = new ComboBox();
            Update = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // cbStatus
            // 
            cbStatus.Font = new Font("Century Gothic", 16.125F);
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "Healthy", "Sick", "Injured", "Under Treatment", "Deceased", "Pregnant", "Recovering" });
            cbStatus.Location = new Point(644, 240);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(378, 60);
            cbStatus.TabIndex = 0;
            // 
            // cbLocation
            // 
            cbLocation.Font = new Font("Century Gothic", 16.125F);
            cbLocation.FormattingEnabled = true;
            cbLocation.Items.AddRange(new object[] { "Savannah Zone", "Rainforest Zone", "Desert Zone", "Aquatic Zone", "Arctic Zone", "Mountain Zone", "Temperate Forest Zone", "Wetlands Zone", "Aviary Zone", "Nocturnal Zone" });
            cbLocation.Location = new Point(644, 315);
            cbLocation.Name = "cbLocation";
            cbLocation.Size = new Size(378, 60);
            cbLocation.TabIndex = 1;
            // 
            // Update
            // 
            Update.Font = new Font("Segoe UI", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Update.Location = new Point(644, 442);
            Update.Name = "Update";
            Update.Size = new Size(378, 97);
            Update.TabIndex = 2;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = true;
            Update.Click += Update_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 16.125F);
            label1.Location = new Point(441, 248);
            label1.Name = "label1";
            label1.Size = new Size(143, 52);
            label1.TabIndex = 3;
            label1.Text = "Status";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 16.125F);
            label2.Location = new Point(426, 323);
            label2.Name = "label2";
            label2.Size = new Size(204, 52);
            label2.TabIndex = 4;
            label2.Text = "Location";
            // 
            // UpdateAnimal
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1663, 776);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Update);
            Controls.Add(cbLocation);
            Controls.Add(cbStatus);
            Name = "UpdateAnimal";
            Text = "UpdateAnimal";
            Load += UpdateAnimal_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbStatus;
        private ComboBox cbLocation;
        private Button Update;
        private Label label1;
        private Label label2;
    }
}