using Shared;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123";

        public int GetTotalEmployees()
        {
            string query = "SELECT COUNT(*) FROM Employees";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void AddEmployee(string fullName, string gender, string phoneNumber, string email, string homeAddress,
                         DateTime dateOfBirth, string bsn, string emergencyContactName,
                         string emergencyContactPhoneNumber, string emergencyContactRelationship, int roleId, string imagePath)
        {
            string insertQuery = "INSERT INTO Employees (FullName, Gender, PhoneNumber, Email, HomeAddress, DateOfBirth, BSN, " +
                                 "EmergencyContactName, EmergencyContactPhoneNumber, EmergencyContactRelationship, RoleID, ProfileImagePath, DateCreated) " +
                                 "VALUES (@FullName, @Gender, @PhoneNumber, @Email, @HomeAddress, @DateOfBirth, @BSN, " +
                                 "@EmergencyContactName, @EmergencyContactPhoneNumber, @EmergencyContactRelationship, @RoleID, @ProfileImagePath, @DateCreated)";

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
                cmd.Parameters.AddWithValue("@DateCreated", DateTime.Now); 

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void UpdateEmployeeProfileImage(int employeeId, string profileImagePath)
        {
            string updateQuery = "UPDATE Employees " +
                                 "SET ProfileImagePath = @ProfileImagePath " +
                                 "WHERE EmployeeID = @EmployeeID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                
                SqlCommand cmd = new SqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId); 
                cmd.Parameters.AddWithValue("@ProfileImagePath", profileImagePath);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateDeletedEmployeeProfileImage(int employeeId, string profileImagePath)
        {
            string updateQuery = "UPDATE DeletedEmployees " +
                                 "SET ProfileImagePath = @ProfileImagePath " +
                                 "WHERE EmployeeID = @EmployeeID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {

                SqlCommand cmd = new SqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                cmd.Parameters.AddWithValue("@ProfileImagePath", profileImagePath);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable LoadEmployees()
        {
            string query = "SELECT e.EmployeeID, e.FullName, e.Gender, e.PhoneNumber, e.Email, e.HomeAddress, FORMAT(e.DateOfBirth, 'dd/MM/yyyy') AS DateOfBirth, e.BSN, " +
                           "e.EmergencyContactName, e.EmergencyContactPhoneNumber, e.EmergencyContactRelationship, r.RoleName, e.ProfileImagePath " +
                           "FROM Employees e " +
                           "INNER JOIN Roles r ON e.RoleID = r.RoleID";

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

        public DataTable LoadDeletedEmployees()
        {
            string query = "SELECT e.EmployeeID, e.FullName, e.Gender, e.PhoneNumber, e.Email, e.HomeAddress, FORMAT(e.DateOfBirth, 'dd/MM/yyyy') AS DateOfBirth, e.BSN, " +
                           "e.EmergencyContactName, e.EmergencyContactPhoneNumber, e.EmergencyContactRelationship, r.RoleName, " +
                           "e.ProfileImagePath, e.DeletionReason, e.DeletedDate " +
                           "FROM DeletedEmployees e " +
                           "INNER JOIN Roles r ON e.RoleID = r.RoleID";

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



        public void DeleteEmployee(int employeeId, string deletionReason)
        {
            string insertQuery = @"
        INSERT INTO DeletedEmployees (EmployeeID, FullName, Gender, PhoneNumber, Email, HomeAddress, DateOfBirth, BSN, EmergencyContactName, EmergencyContactPhoneNumber, EmergencyContactRelationship, RoleID, DeletedDate, DeletionReason)
        SELECT EmployeeID, FullName, Gender, PhoneNumber, Email, HomeAddress, DateOfBirth, BSN, EmergencyContactName, EmergencyContactPhoneNumber, EmergencyContactRelationship, RoleID, GETDATE(), @DeletionReason
        FROM Employees
        WHERE EmployeeID = @EmployeeID";

            string deleteQuery = "DELETE FROM Employees WHERE EmployeeID = @EmployeeID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Insert employee data into DeletedEmployees
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn, transaction))
                        {
                            insertCmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                            insertCmd.Parameters.AddWithValue("@DeletionReason", deletionReason);
                            insertCmd.ExecuteNonQuery();
                        }

                        // Delete the employee from the Employees table
                        using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn, transaction))
                        {
                            deleteCmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                            deleteCmd.ExecuteNonQuery();
                        }

                        
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        
                        transaction.Rollback();
                        Console.WriteLine("An error occurred while transferring employee data.");
                        Console.WriteLine("Error Message: " + ex.Message);
                        Console.WriteLine("Stack Trace: " + ex.StackTrace);
                        throw new Exception("An error occurred while moving the employee to DeletedEmployees.", ex);
                    }
                }
            }
        }

        public void UpdateEmployee(int employeeId, string fullName, string gender, string phoneNumber, string email, string homeAddress,
                            DateTime dateOfBirth, string bsn, string emergencyContactName,
                            string emergencyContactPhoneNumber, string emergencyContactRelationship, int roleId)
        {
            string updateQuery = "UPDATE Employees " +
                         "SET FullName = @FullName, Gender = @Gender, PhoneNumber = @PhoneNumber, Email = @Email, " +
                         "HomeAddress = @HomeAddress, DateOfBirth = @DateOfBirth, BSN = @BSN, " +
                         "EmergencyContactName = @EmergencyContactName, EmergencyContactPhoneNumber = @EmergencyContactPhoneNumber, " +
                         "EmergencyContactRelationship = @EmergencyContactRelationship, RoleID = @RoleID " + 
                         "WHERE EmployeeID = @EmployeeID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId); // Match the EmployeeID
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
                conn.Open();
                cmd.ExecuteNonQuery(); // Execute the update command
            }
        }

        public void UpdateDeletedEmployee(int employeeId, string fullName, string gender, string phoneNumber, string email,
                                  string homeAddress, DateTime dateOfBirth, string bsn, string emergencyContactName,
                                  string emergencyContactPhoneNumber, string emergencyContactRelationship, int roleId)
        {
            string updateQuery = "UPDATE DeletedEmployees " +
                                 "SET FullName = @FullName, Gender = @Gender, PhoneNumber = @PhoneNumber, Email = @Email, " +
                                 "HomeAddress = @HomeAddress, DateOfBirth = @DateOfBirth, BSN = @BSN, " +
                                 "EmergencyContactName = @EmergencyContactName, EmergencyContactPhoneNumber = @EmergencyContactPhoneNumber, " +
                                 "EmergencyContactRelationship = @EmergencyContactRelationship, RoleID = @RoleID " +
                                 "WHERE EmployeeID = @EmployeeID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId); // Match the EmployeeID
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
                conn.Open();
                cmd.ExecuteNonQuery(); // Execute the update command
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
            string query = "SELECT EmployeeID, FullName, Gender, PhoneNumber, Email, HomeAddress, FORMAT(DateOfBirth, 'dd/MM/yyyy') AS DateOfBirth, BSN, EmergencyContactName, " +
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
