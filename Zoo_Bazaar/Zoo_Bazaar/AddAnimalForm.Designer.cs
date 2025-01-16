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
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // labelSpecies
            // 
            labelSpecies.AutoSize = true;
            labelSpecies.Font = new Font("Century Gothic", 16.125F);
            labelSpecies.Location = new Point(49, 907);
            labelSpecies.Margin = new Padding(5, 0, 5, 0);
            labelSpecies.Name = "labelSpecies";
            labelSpecies.Size = new Size(182, 52);
            labelSpecies.TabIndex = 0;
            labelSpecies.Text = "Species";
            // 
            // labelYearOfEntry
            // 
            labelYearOfEntry.AutoSize = true;
            labelYearOfEntry.Font = new Font("Century Gothic", 16.125F);
            labelYearOfEntry.Location = new Point(49, 1457);
            labelYearOfEntry.Margin = new Padding(5, 0, 5, 0);
            labelYearOfEntry.Name = "labelYearOfEntry";
            labelYearOfEntry.Size = new Size(282, 52);
            labelYearOfEntry.TabIndex = 1;
            labelYearOfEntry.Text = "Year of Entry";
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Font = new Font("Century Gothic", 16.125F);
            labelName.Location = new Point(49, 796);
            labelName.Margin = new Padding(5, 0, 5, 0);
            labelName.Name = "labelName";
            labelName.Size = new Size(152, 52);
            labelName.TabIndex = 2;
            labelName.Text = "Name";
            // 
            // labelBirthday
            // 
            labelBirthday.AutoSize = true;
            labelBirthday.Font = new Font("Century Gothic", 16.125F);
            labelBirthday.Location = new Point(49, 1024);
            labelBirthday.Margin = new Padding(5, 0, 5, 0);
            labelBirthday.Name = "labelBirthday";
            labelBirthday.Size = new Size(190, 52);
            labelBirthday.TabIndex = 3;
            labelBirthday.Text = "Birthday";
            // 
            // labelLocation
            // 
            labelLocation.AutoSize = true;
            labelLocation.Font = new Font("Century Gothic", 16.125F);
            labelLocation.Location = new Point(49, 1229);
            labelLocation.Margin = new Padding(5, 0, 5, 0);
            labelLocation.Name = "labelLocation";
            labelLocation.Size = new Size(204, 52);
            labelLocation.TabIndex = 4;
            labelLocation.Text = "Location";
            // 
            // cbSpecies
            // 
            cbSpecies.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSpecies.Font = new Font("Century Gothic", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbSpecies.FormattingEnabled = true;
            cbSpecies.Location = new Point(735, 907);
            cbSpecies.Margin = new Padding(5);
            cbSpecies.Name = "cbSpecies";
            cbSpecies.Size = new Size(333, 60);
            cbSpecies.TabIndex = 7;
            cbSpecies.SelectedIndexChanged += cbSpecies_SelectedIndexChanged;
            // 
            // cbLocation
            // 
            cbLocation.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLocation.Font = new Font("Century Gothic", 16.125F);
            cbLocation.FormattingEnabled = true;
            cbLocation.Items.AddRange(new object[] { "Savannah Zone", "Rainforest Zone", "Desert Zone", "Aquatic Zone", "Arctic Zone", "Mountain Zone", "Temperate Forest Zone", "Wetlands Zone", "Aviary Zone", "Nocturnal Zone" });
            cbLocation.Location = new Point(343, 1229);
            cbLocation.Margin = new Padding(5);
            cbLocation.Name = "cbLocation";
            cbLocation.Size = new Size(333, 60);
            cbLocation.TabIndex = 8;
            // 
            // txbName
            // 
            txbName.Font = new Font("Century Gothic", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txbName.Location = new Point(341, 793);
            txbName.Margin = new Padding(5);
            txbName.Name = "txbName";
            txbName.Size = new Size(333, 60);
            txbName.TabIndex = 10;
            // 
            // btnAddAnimal
            // 
            btnAddAnimal.Font = new Font("Segoe UI", 16.125F);
            btnAddAnimal.Location = new Point(1157, 956);
            btnAddAnimal.Margin = new Padding(5);
            btnAddAnimal.Name = "btnAddAnimal";
            btnAddAnimal.Size = new Size(761, 222);
            btnAddAnimal.TabIndex = 14;
            btnAddAnimal.Text = "Add Animal";
            btnAddAnimal.UseVisualStyleBackColor = true;
            btnAddAnimal.Click += btnAddAnimal_Click;
            // 
            // dtpYearOfEntry
            // 
            dtpYearOfEntry.CustomFormat = "";
            dtpYearOfEntry.Font = new Font("Century Gothic", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpYearOfEntry.Format = DateTimePickerFormat.Short;
            dtpYearOfEntry.Location = new Point(341, 1457);
            dtpYearOfEntry.Margin = new Padding(5);
            dtpYearOfEntry.Name = "dtpYearOfEntry";
            dtpYearOfEntry.Size = new Size(333, 60);
            dtpYearOfEntry.TabIndex = 15;
            dtpYearOfEntry.Value = new DateTime(2024, 11, 18, 0, 58, 22, 0);
            // 
            // dtpBirthday
            // 
            dtpBirthday.Font = new Font("Century Gothic", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpBirthday.Format = DateTimePickerFormat.Short;
            dtpBirthday.ImeMode = ImeMode.NoControl;
            dtpBirthday.Location = new Point(341, 1024);
            dtpBirthday.Margin = new Padding(5);
            dtpBirthday.Name = "dtpBirthday";
            dtpBirthday.Size = new Size(333, 60);
            dtpBirthday.TabIndex = 11;
            // 
            // cbStatus
            // 
            cbStatus.Font = new Font("Century Gothic", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "Healthy", "Sick", "Injured", "Under Treatment", "Deceased", "Pregnant", "Recovering" });
            cbStatus.Location = new Point(341, 1132);
            cbStatus.Margin = new Padding(5);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(333, 60);
            cbStatus.TabIndex = 19;
            // 
            // cbDiet
            // 
            cbDiet.Font = new Font("Century Gothic", 16.125F);
            cbDiet.FormattingEnabled = true;
            cbDiet.Items.AddRange(new object[] { "Carnivore", "Herbivore", "Omnivore", "Insectivore", "Piscivores" });
            cbDiet.Location = new Point(343, 1340);
            cbDiet.Margin = new Padding(5);
            cbDiet.Name = "cbDiet";
            cbDiet.Size = new Size(333, 60);
            cbDiet.TabIndex = 20;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Font = new Font("Century Gothic", 16.125F);
            labelStatus.Location = new Point(49, 1140);
            labelStatus.Margin = new Padding(5, 0, 5, 0);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(143, 52);
            labelStatus.TabIndex = 21;
            labelStatus.Text = "Status";
            // 
            // labelDiet
            // 
            labelDiet.AutoSize = true;
            labelDiet.Font = new Font("Century Gothic", 16.125F);
            labelDiet.Location = new Point(49, 1340);
            labelDiet.Margin = new Padding(5, 0, 5, 0);
            labelDiet.Name = "labelDiet";
            labelDiet.Size = new Size(105, 52);
            labelDiet.TabIndex = 22;
            labelDiet.Text = "Diet";
            // 
            // cbCategories
            // 
            cbCategories.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategories.Font = new Font("Century Gothic", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbCategories.FormattingEnabled = true;
            cbCategories.Items.AddRange(new object[] { "Mammals", "Birds", "Reptiles", "Amphibians", "Fish", "Insects" });
            cbCategories.Location = new Point(341, 907);
            cbCategories.Margin = new Padding(5);
            cbCategories.Name = "cbCategories";
            cbCategories.Size = new Size(333, 60);
            cbCategories.TabIndex = 23;
            cbCategories.SelectedIndexChanged += cbCategories_SelectedIndexChanged;
            // 
            // btnDeleteAnimal
            // 
            btnDeleteAnimal.Font = new Font("Segoe UI", 16.125F);
            btnDeleteAnimal.Location = new Point(1157, 1457);
            btnDeleteAnimal.Margin = new Padding(5);
            btnDeleteAnimal.Name = "btnDeleteAnimal";
            btnDeleteAnimal.Size = new Size(761, 221);
            btnDeleteAnimal.TabIndex = 24;
            btnDeleteAnimal.Text = "Delete Animal";
            btnDeleteAnimal.UseVisualStyleBackColor = true;
            btnDeleteAnimal.Click += btnDeleteAnimal_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(1294, 770);
            button1.Name = "button1";
            button1.Size = new Size(518, 63);
            button1.TabIndex = 25;
            button1.Text = "Switch to Deleted Animals";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnUpdateAnimal
            // 
            btnUpdateAnimal.Font = new Font("Segoe UI", 16.125F);
            btnUpdateAnimal.Location = new Point(1157, 1206);
            btnUpdateAnimal.Margin = new Padding(5);
            btnUpdateAnimal.Name = "btnUpdateAnimal";
            btnUpdateAnimal.Size = new Size(761, 222);
            btnUpdateAnimal.TabIndex = 26;
            btnUpdateAnimal.Text = "Update Animal";
            btnUpdateAnimal.UseVisualStyleBackColor = true;
            btnUpdateAnimal.Click += btnUpdateAnimal_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(569, 43);
            label1.Name = "label1";
            label1.Size = new Size(348, 32);
            label1.TabIndex = 27;
            label1.Text = "Currently showing 'Animals' list";
            // 
            // comboBoxGender
            // 
            comboBoxGender.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGender.Font = new Font("Century Gothic", 16.125F);
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "Male", "Female" });
            comboBoxGender.Location = new Point(341, 1573);
            comboBoxGender.Margin = new Padding(5);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(333, 60);
            comboBoxGender.TabIndex = 28;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 16.125F);
            label2.Location = new Point(49, 1573);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(183, 52);
            label2.TabIndex = 29;
            label2.Text = "Gender";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = Color.WhiteSmoke;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(137, 98);
            dataGridView1.Margin = new Padding(2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(2608, 656);
            dataGridView1.TabIndex = 30;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // AddAnimalForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(2910, 1760);
            Controls.Add(dataGridView1);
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
        private DataGridView dataGridView1;
    }
}