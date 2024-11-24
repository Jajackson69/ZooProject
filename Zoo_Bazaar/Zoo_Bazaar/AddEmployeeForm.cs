using System;
using System.Data;
using System.Windows.Forms;
using DAL;
using BLL;  
using Shared;
using Microsoft.VisualBasic;
using System.Threading.Channels;

namespace Zoo_Bazaar
{
    public partial class AddEmployeeForm : Form
    {
        private readonly IEmployeeService employeeService;

        public AddEmployeeForm(IEmployeeService service)
        {
            InitializeComponent();
            employeeService = service;
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            DataTable employees = employeeService.LoadEmployees();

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
        private void LoadDeletedEmployees()
        {
            DataTable deletedEmployees = employeeService.LoadDeletedEmployees();
            if (deletedEmployees.Rows.Count > 0)
            {
                dataGridView1.DataSource = deletedEmployees;
            }
            else
            {
                MessageBox.Show("No deleted employees found.");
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
                employeeService.AddEmployee(fullName, gender, phoneNumber, email, homeAddress,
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

        private void TerminateContract_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int employeeId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                string deletionReason = Interaction.InputBox("Enter reason for deletion:", "Deletion Reason", "Transferred, resigned, etc.");

                if (!string.IsNullOrEmpty(deletionReason))
                {
                    try
                    {
                        employeeService.DeleteEmployee(employeeId, deletionReason);
                        MessageBox.Show("Employee deleted successfully!");
                        LoadEmployees();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
                else
                {
                    MessageBox.Show("Deletion reason is required.");
                }
            }
            else
            {
                MessageBox.Show("Please select an employee to delete.");
            }
        }

        private bool isShowingEmployees = true;
        private void button1_Click(object sender, EventArgs e)
        {
            if (isShowingEmployees)
            {
                LoadDeletedEmployees();
                label1.Text = "Currently Showing 'DeletedEmployees' list";
                button1.Text = "Switch to Employees";
                AddEmployeeBtn.Visible = false;
                TerminateContract.Visible = false;
            }
            else
            {
                label1.Text = "Currently Showing 'Employees' list";
                LoadEmployees();
                button1.Text = "Switch to Deleted Employees";
                AddEmployeeBtn.Visible = true;
                TerminateContract.Visible = true;
            }
            isShowingEmployees = !isShowingEmployees;
        }
    }
}
