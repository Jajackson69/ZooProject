using Shared;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class ContractRepository : IContractRepository
    {
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123";

        public DataTable GetContractData()
        {
            DataTable contractTable = new DataTable();
            string query = @"SELECT EmployeeID, FullName, Position, Salary, 
                            FORMAT(StartDate, 'dd/MM/yyyy') AS StartDate, 
                            FORMAT(EndDate, 'dd/MM/yyyy') AS EndDate, 
                            ContractType, TermanationStatus, TermanationReason 
                     FROM Contract";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(contractTable);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while loading contract data: " + ex.Message);
                }
            }
            return contractTable;
        }

        public bool ContractExists(int employeeID)
        {
            string query = "SELECT COUNT(*) FROM Contract WHERE EmployeeID = @EmployeeID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public void UpdateContract(int employeeId, string fullName, string position, int salary, DateTime startDate, DateTime endDate, string contractType)
        {
            string query = @"UPDATE Contract 
                     SET FullName = @FullName, Position = @Position, Salary = @Salary, StartDate = @StartDate, EndDate = @EndDate, ContractType = @ContractType
                     WHERE EmployeeID = @EmployeeID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId); // Corrected casing
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Position", position);
                cmd.Parameters.AddWithValue("@Salary", salary);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);
                cmd.Parameters.AddWithValue("@ContractType", contractType);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void InsertContract(int employeeId, string fullName, string position, int salary, DateTime startDate, DateTime endDate, string contractType)
        {
            string query = @"INSERT INTO Contract (EmployeeID, FullName, Position, Salary, StartDate, EndDate, ContractType, TermanationStatus)
                           VALUES (@EmployeeID, @FullName, @Position, @Salary, @StartDate, @EndDate, @ContractType, 'Active')";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EmployeeID", employeeId);
                    command.Parameters.AddWithValue("@FullName", fullName);
                    command.Parameters.AddWithValue("@Position", position);
                    command.Parameters.AddWithValue("@Salary", salary);
                    command.Parameters.AddWithValue("@StartDate", startDate);
                    command.Parameters.AddWithValue("@EndDate", endDate);
                    command.Parameters.AddWithValue("@ContractType", contractType);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void TerminateContract(int employeeId, string position, string contractType, string terminationReason)
        {
            string query = @"UPDATE Contract 
                     SET TermanationStatus = 'Inactive', TermanationReason = @TermanationReason 
                     WHERE EmployeeID = @EmployeeID AND Position = @Position AND ContractType = @ContractType";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EmployeeID", employeeId);
                    command.Parameters.AddWithValue("@Position", position);
                    command.Parameters.AddWithValue("@ContractType", contractType);
                    command.Parameters.AddWithValue("@TermanationReason", terminationReason);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void AddContract(int employeeID, string fullName, string position, int salary, DateTime startDate, DateTime endDate, string contractType)
        {
            string query = @"INSERT INTO Contract (EmployeeID, FullName, Position, Salary, StartDate, EndDate, ContractType, TermanationStatus)
                     VALUES (@EmployeeID, @FullName, @Position, @Salary, @StartDate, @EndDate, @ContractType, 'Active')";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Position", position);
                cmd.Parameters.AddWithValue("@Salary", salary);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);
                cmd.Parameters.AddWithValue("@ContractType", contractType);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}