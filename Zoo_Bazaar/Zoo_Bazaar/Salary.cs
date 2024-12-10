using System;
using System.Data;
using System.Windows.Forms;
using BLL;


namespace Zoo_Bazaar
{
    public partial class Salary : Form
    {
        private readonly IEmployeeService _employeeService;
        private readonly IContractService _contractService;
        public Salary(IEmployeeService employeeService, IContractService contractService)
        {
            InitializeComponent();
            _employeeService = employeeService;
            _contractService = contractService;

            LoadEmployeeData();
            LoadContractData();

            dataGridView1.CellClick += dataGridView1_CellContentClick;
            dataGridViewContracts.CellClick += dataGridViewContracts_CellContentClick;
        }

        private void LoadEmployeeData()
        {
            try
            {
                dataGridView1.DataSource = _employeeService.GetEmployeeData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadContractData()
        {
            try
            {
                dataGridViewContracts.DataSource = _contractService.GetContractData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBoxID.Text = row.Cells["EmployeeID"].Value.ToString();
                textBoxName.Text = row.Cells["FullName"].Value.ToString();
            }
        }

        private void ButtonUpdate_Click(object sender, EventArgs e)
        {
            string position = textBoxPosition.Text;
            string contractType = comboBoxContractType.SelectedItem?.ToString()?.Trim().ToLower();
            int salary;
            DateTime startDate = dateTimePicker1.Value;
            DateTime endDate = dateTimePicker2.Value;

            if (string.IsNullOrEmpty(textBoxID.Text) || string.IsNullOrEmpty(position) || !int.TryParse(textBoxSalary.Text, out salary))
            {
                MessageBox.Show("Please fill in all required fields with valid data.");
                return;
            }

            int employeeID = int.Parse(textBoxID.Text);
            string fullName = textBoxName.Text;

            try
            {
                _contractService.UpdateContract(employeeID, fullName, position, salary, startDate, endDate, contractType);
                MessageBox.Show("Contract updated successfully!");
                LoadContractData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating contract: {ex.Message}");
            }
        }

        private void ButtonClear_Click_1(object sender, EventArgs e)
        {
            textBoxID.Clear();
            textBoxName.Clear();
            textBoxPosition.Clear();
            textBoxSalary.Clear();
<<<<<<< HEAD
            comboBoxContractType.SelectedIndex = -1;
=======
>>>>>>> 0404eb62d3bfb24364fa834556aa1a9d1673e261
            dateTimePicker1.Value = DateTime.Today;
            dateTimePicker2.Value = DateTime.Today;
        }

        private void ButtonTerminate_Click(object sender, EventArgs e)
        {
            if (dataGridViewContracts.CurrentRow == null || dataGridViewContracts.CurrentRow.Cells["EmployeeID"].Value == null)
            {
                MessageBox.Show("Please select a contract to terminate.");
                return;
            }

            int employeeID = Convert.ToInt32(dataGridViewContracts.CurrentRow.Cells["EmployeeID"].Value);
            string position = dataGridViewContracts.CurrentRow.Cells["Position"].Value?.ToString();
            string contractType = dataGridViewContracts.CurrentRow.Cells["ContractType"].Value?.ToString();
            string terminationReason = Microsoft.VisualBasic.Interaction.InputBox("Enter the termination reason:", "Termination Reason", "");

            if (string.IsNullOrWhiteSpace(terminationReason))
            {
                MessageBox.Show("Termination reason cannot be empty.");
                return;
            }

            try
            {
                _contractService.TerminateContract(employeeID, position, contractType, terminationReason);
                MessageBox.Show("Contract terminated successfully.");
                LoadContractData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error terminating contract: {ex.Message}");
            }
        }

        private void dataGridViewContracts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewContracts.Rows[e.RowIndex];

                textBoxID.Text = row.Cells["EmployeeID"].Value.ToString();
                textBoxName.Text = row.Cells["FullName"].Value.ToString();
                textBoxPosition.Text = row.Cells["Position"].Value?.ToString() ?? string.Empty;
                textBoxSalary.Text = row.Cells["Salary"].Value?.ToString() ?? string.Empty;
                string contractType = row.Cells["ContractType"].Value?.ToString();
                comboBoxContractType.SelectedItem = comboBoxContractType.Items.Contains(contractType) ? contractType : null;

                if (row.Cells["StartDate"].Value != DBNull.Value && DateTime.TryParse(row.Cells["StartDate"].Value.ToString(), out DateTime startDate))
                {
                    dateTimePicker1.Value = startDate;
                }
                else
                {
                    dateTimePicker1.Value = DateTime.Today;
                }

                if (row.Cells["EndDate"].Value != DBNull.Value && DateTime.TryParse(row.Cells["EndDate"].Value.ToString(), out DateTime endDate))
                {
                    dateTimePicker2.Value = endDate;
                }
                else
                {
                    dateTimePicker2.Value = DateTime.Today;
                }
            }
        }

        private void Salary_Load(object sender, EventArgs e)
        {

        }

        private void buttonAddContract_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || string.IsNullOrEmpty(textBoxID.Text))
            {
                MessageBox.Show("Please select an employee from the list.");
                return;
            }

            int employeeID = int.Parse(textBoxID.Text);
            string fullName = textBoxName.Text;
            string position = textBoxPosition.Text;
            string contractType = comboBoxContractType.SelectedItem?.ToString()?.Trim().ToLower();
            int salary;
            DateTime startDate = dateTimePicker1.Value;
            DateTime endDate = dateTimePicker2.Value;

            if (string.IsNullOrEmpty(position) || string.IsNullOrEmpty(contractType) || !int.TryParse(textBoxSalary.Text, out salary))
            {
                MessageBox.Show("Please fill in all required fields with valid data.");
                return;
            }

            try
            {
                // Add the contract using the contract service
                _contractService.AddContract(employeeID, fullName, position, salary, startDate, endDate, contractType);

                MessageBox.Show("Contract added successfully!");

                // Reload the contracts to display the newly added contract
                LoadContractData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding contract: {ex.Message}");
            }
        }

        private void ButtonAddContract_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || string.IsNullOrEmpty(textBoxID.Text))
            {
                MessageBox.Show("Please select an employee from the list.");
                return;
            }

            int employeeID = int.Parse(textBoxID.Text);
            string fullName = textBoxName.Text;
            string position = textBoxPosition.Text;
            string contractType = comboBoxContractType.SelectedItem?.ToString()?.Trim().ToLower(); // Get selected contract type
            int salary;
            DateTime startDate = dateTimePicker1.Value;
            DateTime endDate = dateTimePicker2.Value;

            if (string.IsNullOrEmpty(position) || string.IsNullOrEmpty(contractType) || !int.TryParse(textBoxSalary.Text, out salary))
            {
                MessageBox.Show("Please fill in all required fields with valid data.");
                return;
            }

            try
            {
                // Add the contract using the contract service
                _contractService.AddContract(employeeID, fullName, position, salary, startDate, endDate, contractType);

                MessageBox.Show("Contract added successfully!");

                // Reload the contracts to display the newly added contract
                LoadContractData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding contract: {ex.Message}");
            }
        }
    }
}