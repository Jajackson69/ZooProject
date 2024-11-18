using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DAL
{
    public class ScheduleRepository : IScheduleRepository
    {
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123;";

        public DataTable LoadEmployees() 
        {
            string query = "SELECT EmployeeID, FullName, Gender, PhoneNumber, Email FROM Employees";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable employeeTable = new DataTable();
                    conn.Open();
                    adapter.Fill(employeeTable);
                    return employeeTable;
            }
        }
    }
}
