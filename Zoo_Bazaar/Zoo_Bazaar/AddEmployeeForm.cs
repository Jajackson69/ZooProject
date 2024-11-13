using System;
using System.Data;
using System.Windows.Forms;
using DAL;
using BLL;  
using Shared;  

namespace Zoo_Bazaar
{
    public partial class AddEmployeeForm : Form
    {
        private EmployeeService _employeeService;

        public AddEmployeeForm()
        {
            InitializeComponent();
            _employeeService = new EmployeeService(new EmployeeRepository());
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            DataTable employees = _employeeService.LoadEmployees();

            if (employees.Rows.Count > 0)
            {
                dataGridView1.DataSource = employees;
            }
            else
            {
                MessageBox.Show("No employees found.");
                dataGridView1.DataSource = null;
            }
        }

        private void AddEmployeeBtn_Click(object sender, EventArgs e)
        {
            string fullName = textBoxName.Text;
            string gender = comboBoxGender.SelectedItem?.ToString();
            string phoneNumber = textBoxPhoneNumber.Text;
            string email = textBoxEmail.Text;
            string homeAddress = textBoxHomeAdress.Text;
            string bsn = textBoxBSN.Text;
            DateTime dateofbirth = dtpYearOfEntry.Value;
            string emergencyContactName = textBoxEmergencyName.Text;
            string emergencyContactPhoneNumber = textBoxEmergencyPhone.Text;
            string emergencyContactRelationship = textBoxEmergencyRelationship.Text;

            // Select image file
            string imagePath = string.Empty;
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    imagePath = openFileDialog.FileName;
                }
            }

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(phoneNumber) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please fill out all required fields.");
                return;
            }

            if (string.IsNullOrEmpty(gender))
            {
                MessageBox.Show("Please select a gender.");
                return;
            }

            if (comboBoxJobPosition.SelectedItem == null)
            {
                MessageBox.Show("Please select a role.");
                return;
            }

            int roleId = comboBoxJobPosition.SelectedIndex + 1;

            try
            {
                _employeeService.AddEmployee(fullName, gender, phoneNumber, email, homeAddress,
                                             dateofbirth, bsn, emergencyContactName, emergencyContactPhoneNumber,
                                             emergencyContactRelationship, roleId, imagePath); 
                MessageBox.Show("Employee added successfully.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding employee: " + ex.Message);
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                
                string imagePath = selectedRow.Cells["ProfileImagePath"].Value?.ToString();

                if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
                {
                    // Load the image into the PictureBox
                    AddEmployeePicture.Image = System.Drawing.Image.FromFile(imagePath);
                }
                else
                {
                    AddEmployeePicture.Image = null; // Clear the PictureBox if there's no image or the image is missing
                    MessageBox.Show("The selected employee doesn't have an image or the image is missing.");
                }
            }
            else
            {
                AddEmployeePicture.Image = null; // Clear the PictureBox if no employee is selected
            }
        }
    }
}
