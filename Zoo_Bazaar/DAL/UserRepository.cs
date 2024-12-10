using Shared;
using System;
using System.Data.SqlClient;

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
                string query = "SELECT RoleID, Password FROM Customers WHERE Email = @Email";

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
                if (roleId == 4)
                {
                    return LoginStatus.Success;
                }

                return LoginStatus.NotUser;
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

        public void UpdateProfilePicture(string username, string profilePicturePath)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "UPDATE Customers SET ProfilePicture = @ProfilePicture WHERE Email = @Email";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProfilePicture", profilePicturePath);
                    command.Parameters.AddWithValue("@Email", username);
                    command.ExecuteNonQuery();
                }
            }
        }

    }
}
