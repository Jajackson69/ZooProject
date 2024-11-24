namespace Zoo_Bazaar
{
    partial class BreedingChildForm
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
            buttonCancel = new Button();
            buttonValidate = new Button();
            comboBoxHealth = new ComboBox();
            textBoxName = new TextBox();
            comboBoxGender = new ComboBox();
            SuspendLayout();
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(239, 568);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(150, 46);
            buttonCancel.TabIndex = 0;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // buttonValidate
            // 
            buttonValidate.Location = new Point(728, 563);
            buttonValidate.Name = "buttonValidate";
            buttonValidate.Size = new Size(150, 46);
            buttonValidate.TabIndex = 1;
            buttonValidate.Text = "Validate";
            buttonValidate.UseVisualStyleBackColor = true;
            buttonValidate.Click += buttonValidate_Click;
            // 
            // comboBoxHealth
            // 
            comboBoxHealth.FormattingEnabled = true;
            comboBoxHealth.Items.AddRange(new object[] { "Healthy", "Sick", "Injured", "Under Treatment", "Deceased", "Pregnant", "Recovering" });
            comboBoxHealth.Location = new Point(398, 361);
            comboBoxHealth.Name = "comboBoxHealth";
            comboBoxHealth.Size = new Size(242, 40);
            comboBoxHealth.TabIndex = 2;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(398, 206);
            textBoxName.Multiline = true;
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(240, 51);
            textBoxName.TabIndex = 3;
            // 
            // comboBoxGender
            // 
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "Male", "Female" });
            comboBoxGender.Location = new Point(398, 287);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(242, 40);
            comboBoxGender.TabIndex = 4;
            // 
            // BreedingChildForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1609, 743);
            Controls.Add(comboBoxGender);
            Controls.Add(textBoxName);
            Controls.Add(comboBoxHealth);
            Controls.Add(buttonValidate);
            Controls.Add(buttonCancel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "BreedingChildForm";
            Text = "BreedingChildForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCancel;
        private Button buttonValidate;
        private ComboBox comboBoxHealth;
        private TextBox textBoxName;
        private ComboBox comboBoxGender;
    }
}