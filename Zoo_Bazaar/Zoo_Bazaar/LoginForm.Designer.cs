namespace Zoo_Bazaar
{
	partial class LoginForm
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
			pictureBox1 = new PictureBox();
			pictureBox2 = new PictureBox();
			pictureBox3 = new PictureBox();
			panel1 = new Panel();
			panel2 = new Panel();
			BtnLogIn = new Button();
			label1 = new Label();
			TxtUsername = new TextBox();
			TxtPassword = new TextBox();
			BtnExit = new Button();
			LblShowPass = new Label();
			Hidepassword = new CheckBox();
			((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
			((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
			((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
			SuspendLayout();
			// 
			// pictureBox1
			// 
			pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
			pictureBox1.Location = new Point(93, 27);
			pictureBox1.Name = "pictureBox1";
			pictureBox1.Size = new Size(97, 76);
			pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
			pictureBox1.TabIndex = 0;
			pictureBox1.TabStop = false;
			// 
			// pictureBox2
			// 
			pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
			pictureBox2.Location = new Point(22, 152);
			pictureBox2.Name = "pictureBox2";
			pictureBox2.Size = new Size(33, 36);
			pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
			pictureBox2.TabIndex = 5;
			pictureBox2.TabStop = false;
			// 
			// pictureBox3
			// 
			pictureBox3.Image = Properties.Resources.padlock;
			pictureBox3.Location = new Point(22, 230);
			pictureBox3.Name = "pictureBox3";
			pictureBox3.Size = new Size(33, 36);
			pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
			pictureBox3.TabIndex = 5;
			pictureBox3.TabStop = false;
			// 
			// panel1
			// 
			panel1.BackColor = Color.FromArgb(0, 117, 214);
			panel1.ForeColor = Color.ForestGreen;
			panel1.Location = new Point(22, 194);
			panel1.Name = "panel1";
			panel1.Size = new Size(236, 1);
			panel1.TabIndex = 6;
			// 
			// panel2
			// 
			panel2.BackColor = Color.FromArgb(0, 117, 214);
			panel2.Location = new Point(22, 272);
			panel2.Name = "panel2";
			panel2.Size = new Size(236, 1);
			panel2.TabIndex = 6;
			// 
			// BtnLogIn
			// 
			BtnLogIn.BackColor = Color.LightGreen;
			BtnLogIn.FlatAppearance.BorderSize = 0;
			BtnLogIn.FlatStyle = FlatStyle.Flat;
			BtnLogIn.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			BtnLogIn.ForeColor = Color.White;
			BtnLogIn.Location = new Point(22, 312);
			BtnLogIn.Name = "BtnLogIn";
			BtnLogIn.Size = new Size(236, 34);
			BtnLogIn.TabIndex = 7;
			BtnLogIn.Text = "Log in";
			BtnLogIn.UseVisualStyleBackColor = false;
			BtnLogIn.Click += BtnLogIn_Click;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.BackColor = Color.Transparent;
			label1.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			label1.ForeColor = Color.Black;
			label1.Location = new Point(107, 117);
			label1.Name = "label1";
			label1.Size = new Size(62, 20);
			label1.TabIndex = 8;
			label1.Text = "LOG IN";
			// 
			// TxtUsername
			// 
			TxtUsername.BorderStyle = BorderStyle.None;
			TxtUsername.Location = new Point(61, 161);
			TxtUsername.Name = "TxtUsername";
			TxtUsername.Size = new Size(197, 20);
			TxtUsername.TabIndex = 10;
			// 
			// TxtPassword
			// 
			TxtPassword.BorderStyle = BorderStyle.None;
			TxtPassword.Location = new Point(61, 239);
			TxtPassword.Name = "TxtPassword";
			TxtPassword.Size = new Size(197, 20);
			TxtPassword.TabIndex = 10;
			// 
			// BtnExit
			// 
			BtnExit.FlatAppearance.BorderSize = 0;
			BtnExit.FlatStyle = FlatStyle.Flat;
			BtnExit.Location = new Point(93, 377);
			BtnExit.Name = "BtnExit";
			BtnExit.Size = new Size(97, 30);
			BtnExit.TabIndex = 11;
			BtnExit.Text = "Exit";
			BtnExit.UseVisualStyleBackColor = true;
			BtnExit.Click += BtnExit_Click;
			// 
			// LblShowPass
			// 
			LblShowPass.AutoSize = true;
			LblShowPass.Location = new Point(22, 279);
			LblShowPass.Name = "LblShowPass";
			LblShowPass.Size = new Size(106, 20);
			LblShowPass.TabIndex = 12;
			LblShowPass.Text = "Hide Password";
			// 
			// Hidepassword
			// 
			Hidepassword.AutoSize = true;
			Hidepassword.Location = new Point(138, 282);
			Hidepassword.Name = "Hidepassword";
			Hidepassword.Size = new Size(18, 17);
			Hidepassword.TabIndex = 13;
			Hidepassword.UseVisualStyleBackColor = true;
			Hidepassword.CheckedChanged += Hidepassword_CheckedChanged;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.White;
			ClientSize = new Size(290, 439);
			Controls.Add(Hidepassword);
			Controls.Add(LblShowPass);
			Controls.Add(BtnExit);
			Controls.Add(TxtPassword);
			Controls.Add(TxtUsername);
			Controls.Add(label1);
			Controls.Add(BtnLogIn);
			Controls.Add(panel2);
			Controls.Add(panel1);
			Controls.Add(pictureBox3);
			Controls.Add(pictureBox2);
			Controls.Add(pictureBox1);
			ForeColor = Color.DarkSeaGreen;
			FormBorderStyle = FormBorderStyle.None;
			Name = "Form1";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Login";
			MouseDown += Form1_MouseDown;
			((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
			((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
			((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private PictureBox pictureBox1;
		private PictureBox pictureBox2;
		private PictureBox pictureBox3;
		private Panel panel1;
		private Panel panel2;
		private Button BtnLogIn;
		private Label label1;
		private TextBox TxtUsername;
		private TextBox TxtPassword;
		private Button BtnExit;
		private Label LblShowPass;
		private CheckBox Hidepassword;
	}
}
