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
            string query = "SELECT EmployeeID, FullName, Position, Salary, FORMAT(StartDate, 'dd/MM/yyyy') AS StartDate, FORMAT(EndDate, 'dd/MM/yyyy') AS EndDate, ContractType, TermanationStatus, TermanationReason FROM Contract"; // Query to fetch contract data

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
    }
}
