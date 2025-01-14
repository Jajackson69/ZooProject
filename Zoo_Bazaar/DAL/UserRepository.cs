using Shared;
using System;
using System.Data.SqlClient;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace DAL
{
    public class UserRepository : IUserRepository
    {
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123";

        public LoginStatus CheckNonUserCredentials(string email, string password, out int roleId)
        {
            roleId = -1;
            try
            {
                string query = "SELECT RoleID, Password FROM Employees WHERE Email = @Email";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedPassword = reader.GetString(1);
                                roleId = reader.GetInt32(0);

                                if (password != storedPassword)
                                {
                                    return LoginStatus.InvalidPassword;
                                }

                                return LoginStatus.Success;
                            }
                            else
                            {
                                return LoginStatus.UserNotFound;
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                return LoginStatus.DatabaseError;
            }
            catch (Exception)
            {
                return LoginStatus.DatabaseError;
            }
        }

        public LoginStatus CheckUserCredentials(string email, string password, out int roleId)
        {
            roleId = -1;

            try
            {
                // Query to check both Customers and Employees tables
                string query = @"
            SELECT RoleID, Password 
            FROM (
                SELECT RoleID, Password FROM Customers WHERE Email = @Email
                UNION ALL
                SELECT RoleID, Password FROM Employees WHERE Email = @Email
            ) AS CombinedResults";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedPassword = reader.GetString(1);
                                roleId = reader.GetInt32(0);

                                if (password != storedPassword)
                                {
                                    return LoginStatus.InvalidPassword;
                                }

                                return LoginStatus.Success;
                            }
                            else
                            {
                                return LoginStatus.UserNotFound;
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                return LoginStatus.DatabaseError;
            }
            catch (Exception)
            {
                return LoginStatus.DatabaseError;
            }
        }


        public LoginStatus CheckDesktopLogin(string email, string password)
        {
            int roleId;
            var status = CheckNonUserCredentials(email, password, out roleId);

            if (status == LoginStatus.Success)
            {
                if (roleId == 1 || roleId == 2 || roleId == 3)
                {
                    return LoginStatus.Success;
                }

                return LoginStatus.NotAdmin;
            }

            return status;
        }

        public LoginStatus CheckWebLogin(string email, string password)
        {
            int roleId;
            var status = CheckUserCredentials(email, password, out roleId);

            if (status == LoginStatus.Success)
            {
                    return LoginStatus.Success;
            }

            return status;
        }

        public bool RegisterUser(string email, string password, string firstName, string lastName, int roleId)
        {
            try
            {
                string fullName = $"{firstName} {lastName}";

                string query = "INSERT INTO Customers (Email, Password, FullName, RoleID) VALUES (@Email, @Password, @FullName, @RoleID)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@RoleID", roleId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return false;
            }
        }
        public int GetEmployeeIdByEmail(string email)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // SQL query to fetch the employee ID by email
                string query = "SELECT EmployeeID FROM Employees WHERE Email = @Email";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);

                    var result = command.ExecuteScalar();

                    if (result != null)
                    {
                        return Convert.ToInt32(result);
                    }
                    else
                    {
                       
                        return -1;  
                    }
                }
            }
        }

        public int GetCustomerIdByEmail(string email)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // SQL query to fetch the employee ID by email
                string query = "SELECT CustomerID FROM Customers WHERE Email = @Email";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);

                    var result = command.ExecuteScalar();

                    if (result != null)
                    {
                        return Convert.ToInt32(result);
                    }
                    else
                    {

                        return -1;
                    }
                }
            }
        }
        public int GetUserIdByEmail(string email)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // SQL query to fetch the user ID by email from either Customers or Employees
                string query = @"
            SELECT UserID 
            FROM (
                SELECT CustomerID AS UserID FROM Customers WHERE Email = @Email
                UNION ALL
                SELECT EmployeeID AS UserID FROM Employees WHERE Email = @Email
            ) AS CombinedResults";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);

                    var result = command.ExecuteScalar();

                    if (result != null)
                    {
                        return Convert.ToInt32(result);
                    }
                    else
                    {
                        return -1;  // Return -1 if no user is found
                    }
                }
            }
        }

        public void GetCustomerByEmail(string email, out int customerId, out string fullName, out string emailAddress, out string password, out int roleId, out DateTime dateCreated)
        {
            // Initialize output variables
            customerId = -1;
            fullName = null;
            emailAddress = null;
            password = null;
            roleId = -1;
            dateCreated = DateTime.MinValue;

            using (var connection = new SqlConnection(connectionString))
            {
                string query = "SELECT CustomerID, FullName, Email, Password, RoleID, DateCreated FROM Customers WHERE Email = @Email";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Email", email);  // Pass the email parameter

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        customerId = reader.GetInt32(0);
                        fullName = reader.GetString(1);
                        emailAddress = reader.GetString(2);
                        password = reader.GetString(3);
                        roleId = reader.GetInt32(4);
                        dateCreated = reader.GetDateTime(5);
                    }
                }
            }
        }
        public void GetEmployeeByEmail(string email, out int employeeId, out string fullName, out string emailAddress, out string password, out int roleId, out DateTime dateCreated)
        {
            // Initialize output variables
            employeeId = -1;
            fullName = null;
            emailAddress = null;
            password = null;
            roleId = -1;
            dateCreated = DateTime.MinValue;

            using (var connection = new SqlConnection(connectionString))
            {
                string query = "SELECT EmployeeID, FullName, Email, Password, RoleID, DateCreated FROM Employees WHERE Email = @Email";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email); // Pass the email parameter

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            employeeId = reader.GetInt32(0);
                            fullName = reader.GetString(1);
                            emailAddress = reader.GetString(2);
                            password = reader.GetString(3);
                            roleId = reader.GetInt32(4);
                            dateCreated = reader.GetDateTime(5);
                        }
                    }
                }
            }
        }
        public void GetUserByEmail(string email, out int userId, out string fullName, out string emailAddress, out string password, out int roleId, out DateTime dateCreated)
        {
            // Initialize output variables
            userId = -1;
            fullName = null;
            emailAddress = null;
            password = null;
            roleId = -1;
            dateCreated = DateTime.MinValue;

            using (var connection = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT UserID, FullName, Email, Password, RoleID, DateCreated 
            FROM (
                SELECT CustomerID AS UserID, FullName, Email, Password, RoleID, DateCreated FROM Customers WHERE Email = @Email
                UNION ALL
                SELECT EmployeeID AS UserID, FullName, Email, Password, RoleID, DateCreated FROM Employees WHERE Email = @Email
            ) AS CombinedResults";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email); // Pass the email parameter

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userId = reader.GetInt32(0);
                            fullName = reader.GetString(1);
                            emailAddress = reader.GetString(2);
                            password = reader.GetString(3);
                            roleId = reader.GetInt32(4);
                            dateCreated = reader.GetDateTime(5);
                        }
                    }
                }
            }
        }

        public void UpdateProfilePicture(int customerId, string profilePicturePath)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "UPDATE Customers SET ProfilePicture = @ProfilePicture WHERE CustomerID = @CustomerId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProfilePicture", profilePicturePath);
                    command.Parameters.AddWithValue("@CustomerID", customerId);
                    command.ExecuteNonQuery();
                }
            }
        }
        public void UpdateCustomerPassword(int customerId, string password)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "UPDATE Customers SET Password = @Password WHERE CustomerID = @CustomerId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Password", password);
                    command.Parameters.AddWithValue("@CustomerID", customerId);
                    command.ExecuteNonQuery();
                }
            }
        }
        public void UpdateEmployeePassword(int employeeId, string password)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "UPDATE Employees SET Password = @Password WHERE EmployeeID = @EmployeeId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Password", password);
                    command.Parameters.AddWithValue("@EmployeeID", employeeId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public int GetRoleIdByEmail(string email)
        {
            int roleId = 0;
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
            SELECT RoleID 
            FROM Customers 
            WHERE Email = @Email

            UNION ALL

            SELECT RoleID 
            FROM Employees 
            WHERE Email = @Email";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    var result = command.ExecuteScalar();
                    if (result != null)
                    {
                        roleId = Convert.ToInt32(result);
                    }
                }
            }

            return roleId;
        }


        public void UpdateCustomerEmail(int customerId, string email)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "UPDATE Customers SET Email = @Email WHERE CustomerID = @CustomerId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@CustomerID", customerId);
                    command.ExecuteNonQuery();
                }
            }
        }
        public void UpdateEmployeeEmail(int employeeId, string email)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "UPDATE Employees SET Email = @Email WHERE EmployeeID = @EmployeeId";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@EmployeeID", employeeId);
                    command.ExecuteNonQuery();
                }
            }
        }
        public void AddActivityLog(int customerId, string activityType, string oldValue, string newValue)
        {
            string query = @"
        INSERT INTO UserActivityLogs (CustomerId, ActivityType, ActivityTime, OldValue, NewValue) 
        VALUES (@CustomerId, @ActivityType, @ActivityTime, @OldValue, @NewValue)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CustomerId", customerId);
                command.Parameters.AddWithValue("@ActivityType", activityType);
                command.Parameters.AddWithValue("@ActivityTime", DateTime.UtcNow);
                command.Parameters.AddWithValue("@OldValue", oldValue);
                command.Parameters.AddWithValue("@NewValue", newValue);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public string GetRoleNameById(int roleId)
        {
            string query = "SELECT RoleName FROM Roles WHERE RoleID = @RoleID";

            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@RoleID", roleId);

                    connection.Open();
                    var result = command.ExecuteScalar();
                    return result?.ToString() ?? "Unknown Role";
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error fetching role name: {ex.Message}");
                    throw;
                }
            }
        }

    }
}
