namespace Zoo_Bazaar
{
	partial class AddAnimalForm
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
            labelSpecies = new Label();
            labelYearOfEntry = new Label();
            labelName = new Label();
            labelBirthday = new Label();
            labelLocation = new Label();
            cbSpecies = new ComboBox();
            cbLocation = new ComboBox();
            txbName = new TextBox();
            btnAddAnimal = new Button();
            dtpYearOfEntry = new DateTimePicker();
            dataGridView1 = new DataGridView();
            dtpBirthday = new DateTimePicker();
            cbStatus = new ComboBox();
            cbDiet = new ComboBox();
            labelStatus = new Label();
            labelDiet = new Label();
            cbCategories = new ComboBox();
            btnDeleteAnimal = new Button();
            button1 = new Button();
            btnUpdateAnimal = new Button();
            label1 = new Label();
            comboBoxGender = new ComboBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // labelSpecies
            // 
            labelSpecies.AutoSize = true;
            labelSpecies.Location = new Point(59, 78);
            labelSpecies.Margin = new Padding(5, 0, 5, 0);
            labelSpecies.Name = "labelSpecies";
            labelSpecies.Size = new Size(94, 32);
            labelSpecies.TabIndex = 0;
            labelSpecies.Text = "Species";
            // 
            // labelYearOfEntry
            // 
            labelYearOfEntry.AutoSize = true;
            labelYearOfEntry.Location = new Point(5, 395);
            labelYearOfEntry.Margin = new Padding(5, 0, 5, 0);
            labelYearOfEntry.Name = "labelYearOfEntry";
            labelYearOfEntry.Size = new Size(148, 32);
            labelYearOfEntry.TabIndex = 1;
            labelYearOfEntry.Text = "Year of Entry";
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(75, 19);
            labelName.Margin = new Padding(5, 0, 5, 0);
            labelName.Name = "labelName";
            labelName.Size = new Size(78, 32);
            labelName.TabIndex = 2;
            labelName.Text = "Name";
            // 
            // labelBirthday
            // 
            labelBirthday.AutoSize = true;
            labelBirthday.Location = new Point(51, 142);
            labelBirthday.Margin = new Padding(5, 0, 5, 0);
            labelBirthday.Name = "labelBirthday";
            labelBirthday.Size = new Size(102, 32);
            labelBirthday.TabIndex = 3;
            labelBirthday.Text = "Birthday";
            // 
            // labelLocation
            // 
            labelLocation.AutoSize = true;
            labelLocation.Location = new Point(49, 266);
            labelLocation.Margin = new Padding(5, 0, 5, 0);
            labelLocation.Name = "labelLocation";
            labelLocation.Size = new Size(104, 32);
            labelLocation.TabIndex = 4;
            labelLocation.Text = "Location";
            // 
            // cbSpecies
            // 
            cbSpecies.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSpecies.FormattingEnabled = true;
            cbSpecies.Location = new Point(424, 78);
            cbSpecies.Margin = new Padding(5);
            cbSpecies.Name = "cbSpecies";
            cbSpecies.Size = new Size(207, 40);
            cbSpecies.TabIndex = 7;
            cbSpecies.SelectedIndexChanged += cbSpecies_SelectedIndexChanged;
            // 
            // cbLocation
            // 
            cbLocation.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLocation.FormattingEnabled = true;
            cbLocation.Items.AddRange(new object[] { "Savannah Zone", "Rainforest Zone", "Desert Zone", "Aquatic Zone", "Arctic Zone", "Mountain Zone", "Temperate Forest Zone", "Wetlands Zone", "Aviary Zone", "Nocturnal Zone" });
            cbLocation.Location = new Point(182, 266);
            cbLocation.Margin = new Padding(5);
            cbLocation.Name = "cbLocation";
            cbLocation.Size = new Size(207, 40);
            cbLocation.TabIndex = 8;
            // 
            // txbName
            // 
            txbName.Location = new Point(182, 12);
            txbName.Margin = new Padding(5);
            txbName.Name = "txbName";
            txbName.Size = new Size(207, 39);
            txbName.TabIndex = 10;
            // 
            // btnAddAnimal
            // 
            btnAddAnimal.Location = new Point(467, 192);
            btnAddAnimal.Margin = new Padding(5);
            btnAddAnimal.Name = "btnAddAnimal";
            btnAddAnimal.Size = new Size(364, 106);
            btnAddAnimal.TabIndex = 14;
            btnAddAnimal.Text = "Add Animal";
            btnAddAnimal.UseVisualStyleBackColor = true;
            btnAddAnimal.Click += btnAddAnimal_Click;
            // 
            // dtpYearOfEntry
            // 
            dtpYearOfEntry.CustomFormat = "";
            dtpYearOfEntry.Format = DateTimePickerFormat.Short;
            dtpYearOfEntry.Location = new Point(182, 395);
            dtpYearOfEntry.Margin = new Padding(5);
            dtpYearOfEntry.Name = "dtpYearOfEntry";
            dtpYearOfEntry.Size = new Size(207, 39);
            dtpYearOfEntry.TabIndex = 15;
            dtpYearOfEntry.Value = new DateTime(2024, 11, 18, 0, 58, 22, 0);
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(59, 531);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(2068, 906);
            dataGridView1.TabIndex = 17;
            // 
            // dtpBirthday
            // 
            dtpBirthday.Format = DateTimePickerFormat.Short;
            dtpBirthday.ImeMode = ImeMode.NoControl;
            dtpBirthday.Location = new Point(182, 142);
            dtpBirthday.Margin = new Padding(5);
            dtpBirthday.Name = "dtpBirthday";
            dtpBirthday.Size = new Size(207, 39);
            dtpBirthday.TabIndex = 11;
            // 
            // cbStatus
            // 
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "Healthy", "Sick", "Injured", "Under Treatment", "Deceased", "Pregnant", "Recovering" });
            cbStatus.Location = new Point(182, 203);
            cbStatus.Margin = new Padding(5);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(207, 40);
            cbStatus.TabIndex = 19;
            // 
            // cbDiet
            // 
            cbDiet.FormattingEnabled = true;
            cbDiet.Items.AddRange(new object[] { "Carnivore", "Herbivore", "Omnivore", "Insectivore", "Piscivores" });
            cbDiet.Location = new Point(182, 329);
            cbDiet.Margin = new Padding(5);
            cbDiet.Name = "cbDiet";
            cbDiet.Size = new Size(207, 40);
            cbDiet.TabIndex = 20;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(75, 206);
            labelStatus.Margin = new Padding(5, 0, 5, 0);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(78, 32);
            labelStatus.TabIndex = 21;
            labelStatus.Text = "Status";
            // 
            // labelDiet
            // 
            labelDiet.AutoSize = true;
            labelDiet.Location = new Point(95, 332);
            labelDiet.Margin = new Padding(5, 0, 5, 0);
            labelDiet.Name = "labelDiet";
            labelDiet.Size = new Size(58, 32);
            labelDiet.TabIndex = 22;
            labelDiet.Text = "Diet";
            // 
            // cbCategories
            // 
            cbCategories.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategories.FormattingEnabled = true;
            cbCategories.Items.AddRange(new object[] { "Mammals", "Birds", "Reptiles", "Amphibians", "Fish", "Insects" });
            cbCategories.Location = new Point(182, 78);
            cbCategories.Margin = new Padding(5);
            cbCategories.Name = "cbCategories";
            cbCategories.Size = new Size(207, 40);
            cbCategories.TabIndex = 23;
            cbCategories.SelectedIndexChanged += cbCategories_SelectedIndexChanged;
            // 
            // btnDeleteAnimal
            // 
            btnDeleteAnimal.Location = new Point(467, 344);
            btnDeleteAnimal.Margin = new Padding(5);
            btnDeleteAnimal.Name = "btnDeleteAnimal";
            btnDeleteAnimal.Size = new Size(364, 106);
            btnDeleteAnimal.TabIndex = 24;
            btnDeleteAnimal.Text = "Delete Animal";
            btnDeleteAnimal.UseVisualStyleBackColor = true;
            btnDeleteAnimal.Click += btnDeleteAnimal_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(1037, 445);
            button1.Name = "button1";
            button1.Size = new Size(518, 63);
            button1.TabIndex = 25;
            button1.Text = "Switch to Deleted Animals";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnUpdateAnimal
            // 
            btnUpdateAnimal.Location = new Point(961, 192);
            btnUpdateAnimal.Margin = new Padding(5);
            btnUpdateAnimal.Name = "btnUpdateAnimal";
            btnUpdateAnimal.Size = new Size(361, 106);
            btnUpdateAnimal.TabIndex = 26;
            btnUpdateAnimal.Text = "Update Animal";
            btnUpdateAnimal.UseVisualStyleBackColor = true;
            btnUpdateAnimal.Click += btnUpdateAnimal_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(550, 496);
            label1.Name = "label1";
            label1.Size = new Size(348, 32);
            label1.TabIndex = 27;
            label1.Text = "Currently showing 'Animals' list";
            // 
            // comboBoxGender
            // 
            comboBoxGender.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "Male", "Female" });
            comboBoxGender.Location = new Point(182, 462);
            comboBoxGender.Margin = new Padding(5);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(207, 40);
            comboBoxGender.TabIndex = 28;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(61, 462);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(92, 32);
            label2.TabIndex = 29;
            label2.Text = "Gender";
            // 
            // AddAnimalForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1595, 1147);
            Controls.Add(label2);
            Controls.Add(comboBoxGender);
            Controls.Add(label1);
            Controls.Add(btnUpdateAnimal);
            Controls.Add(button1);
            Controls.Add(btnDeleteAnimal);
            Controls.Add(cbCategories);
            Controls.Add(labelDiet);
            Controls.Add(labelStatus);
            Controls.Add(cbDiet);
            Controls.Add(cbStatus);
            Controls.Add(dataGridView1);
            Controls.Add(dtpYearOfEntry);
            Controls.Add(btnAddAnimal);
            Controls.Add(dtpBirthday);
            Controls.Add(txbName);
            Controls.Add(cbLocation);
            Controls.Add(cbSpecies);
            Controls.Add(labelLocation);
            Controls.Add(labelBirthday);
            Controls.Add(labelName);
            Controls.Add(labelYearOfEntry);
            Controls.Add(labelSpecies);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(5);
            Name = "AddAnimalForm";
            Text = " ";
            Load += AddAnimal_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSpecies;
        private Label labelYearOfEntry;
        private Label labelName;
        private Label labelBirthday;
        private Label labelLocation;
        private ComboBox cbSpecies;
        private ComboBox cbLocation;
        private TextBox txbName;
        private Button btnAddAnimal;
        private DateTimePicker dtpYearOfEntry;
        private DataGridView dataGridView1;
        private DateTimePicker dtpBirthday;
        private ComboBox cbStatus;
        private ComboBox cbDiet;
        private Label labelStatus;
        private Label labelDiet;
        private ComboBox cbCategories;
        private Button btnDeleteAnimal;
        private Button button1;
        private Button btnUpdateAnimal;
        private Label label1;
        private ComboBox comboBoxGender;
        private Label label2;
    }
}