using Shared;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123";

        public void AddEmployee(string fullName, string gender, string phoneNumber, string email, string homeAddress,
                                 DateTime dateOfBirth, string bsn, string emergencyContactName,
                                 string emergencyContactPhoneNumber, string emergencyContactRelationship, int roleId, string imagePath)
        {
            string insertQuery = "INSERT INTO Employees (FullName, Gender, PhoneNumber, Email, HomeAddress, DateOfBirth, BSN, " +
                                 "EmergencyContactName, EmergencyContactPhoneNumber, EmergencyContactRelationship, RoleID, ProfileImagePath) " +
                                 "VALUES (@FullName, @Gender, @PhoneNumber, @Email, @HomeAddress, @DateOfBirth, @BSN, " +
                                 "@EmergencyContactName, @EmergencyContactPhoneNumber, @EmergencyContactRelationship, @RoleID, @ProfileImagePath)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(insertQuery, conn);
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@HomeAddress", homeAddress);
                cmd.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
                cmd.Parameters.AddWithValue("@BSN", bsn);
                cmd.Parameters.AddWithValue("@EmergencyContactName", emergencyContactName);
                cmd.Parameters.AddWithValue("@EmergencyContactPhoneNumber", emergencyContactPhoneNumber);
                cmd.Parameters.AddWithValue("@EmergencyContactRelationship", emergencyContactRelationship);
                cmd.Parameters.AddWithValue("@RoleID", roleId);
                cmd.Parameters.AddWithValue("@ProfileImagePath", imagePath);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable LoadEmployees()
        {
            string query = "SELECT EmployeeID, FullName, Gender, PhoneNumber, Email, HomeAddress, DateOfBirth, BSN, EmergencyContactName, " +
                           "EmergencyContactPhoneNumber, EmergencyContactRelationship, RoleID, ProfileImagePath FROM Employees";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();

                conn.Open();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }

        public void DeleteEmployee(int employeeId)
        {
            string deleteQuery = "DELETE FROM Employees WHERE EmployeeID = @EmployeeID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable GetEmployeeData()
        {
            DataTable employeeTable = new DataTable();
            string query = "SELECT * FROM Employees";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.Fill(employeeTable);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while loading employee data: " + ex.Message);
                }
            }
            return employeeTable;
        }
        public Employee GetEmployeeById(int employeeId)
        {
            string query = "SELECT EmployeeID, FullName, Gender, PhoneNumber, Email, HomeAddress, DateOfBirth, BSN, EmergencyContactName, " +
                           "EmergencyContactPhoneNumber, EmergencyContactRelationship, RoleID, ProfileImagePath FROM Employees WHERE EmployeeID = @EmployeeID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Employee(
                        (int)reader["EmployeeID"],
                        reader["FullName"].ToString(),
                        reader["Gender"].ToString(),
                        reader["PhoneNumber"].ToString(),
                        reader["Email"].ToString(),
                        reader["HomeAddress"].ToString(),
                        (DateTime)reader["DateOfBirth"],
                        reader["BSN"].ToString(),
                        reader["EmergencyContactName"].ToString(),
                        reader["EmergencyContactPhoneNumber"].ToString(),
                        reader["EmergencyContactRelationship"].ToString(),
                        (int)reader["RoleID"],
                        reader["ProfileImagePath"].ToString()
                    );
                }
                else
                {
                    return null;
                }
            }
        }
    }
}
