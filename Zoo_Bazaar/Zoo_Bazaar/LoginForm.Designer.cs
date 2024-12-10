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
            pictureBox1.Location = new Point(151, 43);
            pictureBox1.Margin = new Padding(5, 5, 5, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(158, 122);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(36, 243);
            pictureBox2.Margin = new Padding(5, 5, 5, 5);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(54, 58);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.padlock;
            pictureBox3.Location = new Point(36, 368);
            pictureBox3.Margin = new Padding(5, 5, 5, 5);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(54, 58);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 117, 214);
            panel1.ForeColor = Color.ForestGreen;
            panel1.Location = new Point(36, 310);
            panel1.Margin = new Padding(5, 5, 5, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(384, 2);
            panel1.TabIndex = 6;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 117, 214);
            panel2.Location = new Point(36, 435);
            panel2.Margin = new Padding(5, 5, 5, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(384, 2);
            panel2.TabIndex = 6;
            // 
            // BtnLogIn
            // 
            BtnLogIn.BackColor = Color.LightGreen;
            BtnLogIn.FlatAppearance.BorderSize = 0;
            BtnLogIn.FlatStyle = FlatStyle.Flat;
            BtnLogIn.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BtnLogIn.ForeColor = Color.White;
            BtnLogIn.Location = new Point(36, 499);
            BtnLogIn.Margin = new Padding(5, 5, 5, 5);
            BtnLogIn.Name = "BtnLogIn";
            BtnLogIn.Size = new Size(384, 54);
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
            label1.Location = new Point(174, 187);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(97, 30);
            label1.TabIndex = 8;
            label1.Text = "LOG IN";
            // 
            // TxtUsername
            // 
            TxtUsername.BorderStyle = BorderStyle.None;
            TxtUsername.Location = new Point(99, 258);
            TxtUsername.Margin = new Padding(5, 5, 5, 5);
            TxtUsername.Name = "TxtUsername";
            TxtUsername.Size = new Size(320, 32);
            TxtUsername.TabIndex = 10;
            // 
            // TxtPassword
            // 
            TxtPassword.BorderStyle = BorderStyle.None;
            TxtPassword.Location = new Point(99, 382);
            TxtPassword.Margin = new Padding(5, 5, 5, 5);
            TxtPassword.Name = "TxtPassword";
            TxtPassword.PasswordChar = '*';
            TxtPassword.Size = new Size(320, 32);
            TxtPassword.TabIndex = 10;
            // 
            // BtnExit
            // 
            BtnExit.FlatAppearance.BorderSize = 0;
            BtnExit.FlatStyle = FlatStyle.Flat;
            BtnExit.Location = new Point(151, 603);
            BtnExit.Margin = new Padding(5, 5, 5, 5);
            BtnExit.Name = "BtnExit";
            BtnExit.Size = new Size(158, 48);
            BtnExit.TabIndex = 11;
            BtnExit.Text = "Exit";
            BtnExit.UseVisualStyleBackColor = true;
            BtnExit.Click += BtnExit_Click;
            // 
            // LblShowPass
            // 
            LblShowPass.AutoSize = true;
            LblShowPass.Location = new Point(36, 446);
            LblShowPass.Margin = new Padding(5, 0, 5, 0);
            LblShowPass.Name = "LblShowPass";
            LblShowPass.Size = new Size(168, 32);
            LblShowPass.TabIndex = 12;
            LblShowPass.Text = "Hide Password";
            // 
            // Hidepassword
            // 
            Hidepassword.AutoSize = true;
            Hidepassword.Location = new Point(224, 451);
            Hidepassword.Margin = new Padding(5, 5, 5, 5);
            Hidepassword.Name = "Hidepassword";
            Hidepassword.Size = new Size(28, 27);
            Hidepassword.TabIndex = 13;
            Hidepassword.UseVisualStyleBackColor = true;
            Hidepassword.CheckedChanged += Hidepassword_CheckedChanged;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(471, 702);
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
            Margin = new Padding(5, 5, 5, 5);
            Name = "LoginForm";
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
