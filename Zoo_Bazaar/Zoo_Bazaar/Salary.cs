using DAL;
using System.Data;
using System.Data.SqlClient;

//Remove usage of database here, Only BLL should be used to refer DAL
//fix date, set it to european standards dd/MM/yyyy
namespace Zoo_Bazaar
{
    public partial class Salary : Form
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IContractRepository _contractRepository;
        public Salary(IEmployeeRepository employeeRepository, IContractRepository contractRepository)
        {
            InitializeComponent();
            _employeeRepository = employeeRepository;
            _contractRepository = contractRepository;

            LoadEmployeeData();
            LoadContractData();

            dataGridView1.CellClick += dataGridView1_CellContentClick;
            dataGridViewContracts.CellClick += dataGridViewContracts_CellContentClick;
        }

        private void LoadEmployeeData()
        {
            try
            {
                dataGridView1.DataSource = _employeeRepository.GetEmployeeData();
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
                dataGridViewContracts.DataSource = _contractRepository.GetContractData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ButtonAddSalary_Click(object sender, EventArgs e)
        {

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
            int salary;
            string contractType = textBoxContractType.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(position))
            {
                MessageBox.Show("Position must be filled in as a text value.");
                return;
            }

            if (!int.TryParse(textBoxSalary.Text, out salary))
            {
                MessageBox.Show("Salary must be a valid integer.");
                return;
            }

            if (contractType != "full-time" && contractType != "part-time")
            {
                MessageBox.Show("Contract Type must be either 'Full-Time' or 'Part-Time'.");
                return;
            }

            DateTime startDate = dateTimePicker1.Value;
            DateTime endDate = dateTimePicker2.Value;

            if (string.IsNullOrEmpty(textBoxID.Text))
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            int employeeID = int.Parse(textBoxID.Text);
            string fullName = textBoxName.Text;

            string connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123;";

            string checkQuery = "SELECT COUNT(*) FROM Contract WHERE EmployeeID = @EmployeeID";
            string updateQuery = @"UPDATE Contract 
                           SET FullName = @FullName, Position = @Position, Salary = @Salary, StartDate = @StartDate, EndDate = @EndDate, 
                               ContractType = @ContractType, TermanationStatus = 'Active', TermanationReason = NULL
                           WHERE EmployeeID = @EmployeeID";
            string insertQuery = @"INSERT INTO Contract (EmployeeID, FullName, Position, Salary, FORMAT(StartDate, 'dd/MM/yyyy') AS StartDate, FORMAT(EndDate, 'dd/MM/yyyy') AS EndDate, ContractType, TermanationStatus)
                           VALUES (@EmployeeID, @FullName, @Position, @Salary, @StartDate, @EndDate, @ContractType, 'Active')";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@EmployeeID", employeeID);
                        int exists = (int)checkCommand.ExecuteScalar();

                        if (exists > 0)
                        {
                            using (SqlCommand command = new SqlCommand(updateQuery, connection))
                            {
                                command.Parameters.AddWithValue("@EmployeeID", employeeID);
                                command.Parameters.AddWithValue("@FullName", fullName);
                                command.Parameters.AddWithValue("@Position", position);
                                command.Parameters.AddWithValue("@Salary", salary);
                                command.Parameters.AddWithValue("@StartDate", startDate);
                                command.Parameters.AddWithValue("@EndDate", endDate);
                                command.Parameters.AddWithValue("@ContractType", contractType);

                                command.ExecuteNonQuery();
                                MessageBox.Show("Contract information successfully updated and marked as active.");
                            }
                        }
                        else
                        {
                            using (SqlCommand command = new SqlCommand(insertQuery, connection))
                            {
                                command.Parameters.AddWithValue("@EmployeeID", employeeID);
                                command.Parameters.AddWithValue("@FullName", fullName);
                                command.Parameters.AddWithValue("@Position", position);
                                command.Parameters.AddWithValue("@Salary", salary);
                                command.Parameters.AddWithValue("@StartDate", startDate);
                                command.Parameters.AddWithValue("@EndDate", endDate);
                                command.Parameters.AddWithValue("@ContractType", contractType);

                                command.ExecuteNonQuery();
                                MessageBox.Show("Contract information successfully added and marked as active.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while adding or updating contract data: " + ex.Message);
                }
            }

            LoadContractData();
            ButtonClear_Click_1(null, null);
        }

        private void ButtonClear_Click_1(object sender, EventArgs e)
        {
            textBoxID.Clear();
            textBoxName.Clear();
            textBoxPosition.Clear();
            textBoxSalary.Clear();
            textBoxContractType.Clear();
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

            string terminationReason = Microsoft.VisualBasic.Interaction.InputBox("Please enter a termination reason:", "Termination Reason", "");

            if (string.IsNullOrWhiteSpace(terminationReason))
            {
                MessageBox.Show("Termination reason cannot be empty.");
                return;
            }

            string connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123;";

            string updateQuery = @"UPDATE Contract 
                           SET TermanationStatus = 'Inactive', TermanationReason = @TermanationReason 
                           WHERE EmployeeID = @EmployeeID AND Position = @Position AND ContractType = @ContractType";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@EmployeeID", employeeID);
                        command.Parameters.AddWithValue("@Position", position);
                        command.Parameters.AddWithValue("@ContractType", contractType);
                        command.Parameters.AddWithValue("@TermanationReason", terminationReason);

                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Contract has been terminated and marked as inactive.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while terminating the contract: " + ex.Message);
                }
            }

            LoadContractData();
            ButtonClear_Click_1(null, null);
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
                textBoxContractType.Text = row.Cells["ContractType"].Value?.ToString() ?? string.Empty;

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
    }
}
