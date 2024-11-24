using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using BLL;
using Shared;

namespace Zoo_Bazaar
{
    public partial class LoginForm : Form
    {
        private readonly IUserService _userService;

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        public LoginForm(IUserService userService)
        {
            InitializeComponent();
            this.MouseDown += new MouseEventHandler(Form1_MouseDown);
            _userService = userService;
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Hidepassword_CheckedChanged(object sender, EventArgs e)
        {
            TxtPassword.UseSystemPasswordChar = Hidepassword.Checked;
        }

        private void BtnLogIn_Click(object sender, EventArgs e)
        {
            string email = TxtUsername.Text;
            string password = TxtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoginStatus status = _userService.CheckDesktopLogin(email, password);

            switch (status)
            {
                case LoginStatus.Success:
                    // Get the employee ID by email
                    int employeeId = _userService.GetEmployeeIdByEmail(email);
                    if (employeeId != -1)
                    {
                        LoggedInUser.EmployeeId = employeeId;
                        LoggedInUser.Username = email;  // Optionally store the username too

                        MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        OpenMainWindow();
                    }
                    else
                    {
                        MessageBox.Show("Employee not found. Please check your email.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;

                case LoginStatus.UserNotFound:
                    MessageBox.Show("User not found. Please check your email.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                case LoginStatus.InvalidPassword:
                    MessageBox.Show("Invalid password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                case LoginStatus.NotAdmin:
                    MessageBox.Show("You do not have admin access to the desktop application.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                case LoginStatus.DatabaseError:
                    MessageBox.Show("An error occurred while accessing the database. Please try again later.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;

                default:
                    MessageBox.Show("An unknown error occurred. Please try again later.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        private void OpenMainWindow()
        {
            MainPage mainWindow = new MainPage();
            mainWindow.Show();
            this.Hide();
        }
    }
}
