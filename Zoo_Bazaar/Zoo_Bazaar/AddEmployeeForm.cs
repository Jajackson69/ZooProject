using System;
using System.Data;
using System.Windows.Forms;
using DAL;
using BLL;
using Shared;
using Microsoft.VisualBasic;
using System.Threading.Channels;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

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
                LoadEmployees();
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
                    AddEmployeePicture.Image = System.Drawing.Image.FromFile(imagePath);
                }
                else
                {
                    AddEmployeePicture.Image = null;
                }
            }
            else
            {
                AddEmployeePicture.Image = null;
            }
        }

        private void TerminateContract_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int employeeId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                string deletionReason = Interaction.InputBox("Enter reason for deletion:", "Deletion Reason", "Fired, End of Contract");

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

        private void UpdateDataBtn_Click(object sender, EventArgs e)
        {
            if (isShowingEmployees)
            {
                UpdateEmployee();
            }
            else
            {
                UpdateDeletedEmployee();
            }
        }

        private void UpdateEmployee()
        {
            int employeeId = int.Parse(textBoxID.Text);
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
            int roleId = comboBoxJobPosition.SelectedIndex + 1;

            try
            {
                employeeService.UpdateEmployee(employeeId, fullName, gender, phoneNumber, email, homeAddress, dateofbirth, bsn,
                                               emergencyContactName, emergencyContactPhoneNumber, emergencyContactRelationship, roleId);

                MessageBox.Show("Employee data updated successfully!");
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating employee data: {ex.Message}");
            }
        }

        private void UpdateDeletedEmployee()
        {
            int employeeId = int.Parse(textBoxID.Text);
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
            int roleId = comboBoxJobPosition.SelectedItem switch
            {
                "Caretaker" => 1,
                "Manager" => 2,
                "Receptionist" => 3,
                _ => throw new Exception("Invalid job position selected!")
            };

            try
            {
                employeeService.UpdateDeletedEmployee(employeeId, fullName, gender, phoneNumber, email, homeAddress, dateofbirth, bsn,
                                               emergencyContactName, emergencyContactPhoneNumber, emergencyContactRelationship, roleId);

                MessageBox.Show("Deleted Employee data updated successfully!");
                LoadDeletedEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating employee data: {ex.Message}");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBoxID.Text = row.Cells["EmployeeID"].Value.ToString();
                textBoxName.Text = row.Cells["FullName"].Value.ToString();
                comboBoxGender.SelectedItem = row.Cells["Gender"].Value.ToString();
                textBoxPhoneNumber.Text = row.Cells["PhoneNumber"].Value.ToString();
                textBoxEmail.Text = row.Cells["Email"].Value.ToString();
                textBoxHomeAdress.Text = row.Cells["HomeAddress"].Value.ToString();
                textBoxBSN.Text = row.Cells["BSN"].Value.ToString();
                string dateOfBirthString = row.Cells["DateOfBirth"].Value.ToString();
                try
                {
                    DateTime parsedDate = DateTime.ParseExact(dateOfBirthString, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    dtpYearOfEntry.Value = parsedDate;
                }
                catch (FormatException)
                {
                    MessageBox.Show("Invalid date format. Ensure the date is in dd/MM/yyyy format.");
                }
                textBoxEmergencyName.Text = row.Cells["EmergencyContactName"].Value.ToString();
                textBoxEmergencyPhone.Text = row.Cells["EmergencyContactPhoneNumber"].Value.ToString();
                textBoxEmergencyRelationship.Text = row.Cells["EmergencyContactRelationship"].Value.ToString();
                string rolePosition = row.Cells["RoleName"].Value.ToString();
                if (comboBoxJobPosition.Items.Contains(rolePosition))
                {
                    comboBoxJobPosition.SelectedItem = rolePosition;
                }
                else
                {
                    MessageBox.Show($"The role '{rolePosition}' is not available in the list of job positions.");
                }
            }
        }

        private void ImportDataBtn_Click(object sender, EventArgs e)
        {
            if (isShowingEmployees)
            {
                ChangeProfileEmployee();
            }
            else
            {
                ChangeProfileDeletedEmployee();
            }
        }

        private void ChangeProfileEmployee()
        {
            int employeeId = int.Parse(textBoxID.Text);
            string imagePath = string.Empty;
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    imagePath = openFileDialog.FileName;
                }
            }
            employeeService.UpdateEmployeeProfileImage(employeeId, imagePath);
            LoadEmployees();
        }

        private void ChangeProfileDeletedEmployee()
        {
            int employeeId = int.Parse(textBoxID.Text);
            string imagePath = string.Empty;
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    imagePath = openFileDialog.FileName;
                }
            }
            employeeService.UpdateDeletedEmployeeProfileImage(employeeId, imagePath);
            LoadDeletedEmployees();
        }

        private void AddEmployeePicture_Click(object sender, EventArgs e)
        {

        }
    }
}
