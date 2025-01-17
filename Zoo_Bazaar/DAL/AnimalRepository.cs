using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class AnimalRepository : IAnimalRepository
    {
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123";

        public int GetTotalAnimals()
        {
            string query = "SELECT COUNT(*) FROM Animals";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }


        public void AddAnimal(string name, string species, int age, string gender, string healthStatus, string enclosure, DateTime dateOfBirth, string diet, DateTime entryDate, string reasonForEntry)
        {
            string insertQuery = "INSERT INTO Animals (Name, Species, Age, Gender, HealthStatus, Enclosure, DateOfBirth, Diet, EntryDate, ReasonForEntry) " +
                                 "VALUES (@Name, @Species, @Age, @Gender, @HealthStatus, @Enclosure, @DateOfBirth, @Diet, @EntryDate, @ReasonForEntry)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(insertQuery, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Species", species);
                cmd.Parameters.AddWithValue("@Age", age);
                cmd.Parameters.AddWithValue("@Gender", gender); 
                cmd.Parameters.AddWithValue("@HealthStatus", healthStatus);
                cmd.Parameters.AddWithValue("@Enclosure", enclosure);
                cmd.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
                cmd.Parameters.AddWithValue("@Diet", diet);
                cmd.Parameters.AddWithValue("@EntryDate", entryDate);
                cmd.Parameters.AddWithValue("@ReasonForEntry", reasonForEntry);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void LogUpdate(int employeeId, string section, string updateInfo)
        {
            string query = "INSERT INTO Updates (EmployeeID, Section, UpdateInfo) VALUES (@EmployeeID, @Section, @UpdateInfo)";
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EmployeeID", employeeId);
                    command.Parameters.AddWithValue("@Section", section);
                    command.Parameters.AddWithValue("@UpdateInfo", updateInfo);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteAnimal(int animalId, string deletionReason)
        {
            string insertQuery = @"
        INSERT INTO DeletedAnimals (AnimalID, Name, Species, Age, Gender, HealthStatus, Enclosure, DateOfBirth, Diet, EntryDate, DeletionDate, DeletionReason)
        SELECT AnimalID, Name, Species, Age, Gender, HealthStatus, Enclosure, DateOfBirth, Diet, EntryDate, GETDATE(), @DeletionReason
        FROM Animals
        WHERE AnimalID = @AnimalID";

            string deleteQuery = "DELETE FROM Animals WHERE AnimalID = @AnimalID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn, transaction))
                        {
                            insertCmd.Parameters.AddWithValue("@AnimalID", animalId);
                            insertCmd.Parameters.AddWithValue("@DeletionReason", deletionReason);
                            insertCmd.ExecuteNonQuery();
                        }

                        using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn, transaction))
                        {
                            deleteCmd.Parameters.AddWithValue("@AnimalID", animalId);
                            deleteCmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine("An error occurred while transferring animal data.");
                        Console.WriteLine("Error Message: " + ex.Message);
                        Console.WriteLine("Stack Trace: " + ex.StackTrace);
                        throw new Exception("An error occurred while moving the animal to DeletedAnimals.", ex);
                    }
                }
            }
        }

        public DataTable LoadAnimals()
        {
            string query = "SELECT AnimalID, Name, Species, Age, Gender, HealthStatus, Enclosure, FORMAT(DateOfBirth, 'dd/MM/yyyy') AS DateOfBirth, Diet, FORMAT(EntryDate, 'dd/MM/yyyy') AS EntryDate, ReasonForEntry FROM Animals";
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

        public DataTable LoadDeletedAnimals()
        {
            string query = "SELECT AnimalID, Name, Species, Age, Gender, HealthStatus, Enclosure, FORMAT(DateOfBirth, 'dd/MM/yyyy') AS DateOfBirth,  Diet, FORMAT(EntryDate, 'dd/MM/yyyy') AS EntryDate, FORMAT(DeletionDate, 'dd/MM/yyyy') AS DeletionDate, DeletionReason FROM DeletedAnimals";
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

        public void UpdateAnimal(int animalId, string newLocation, string newStatus)
        {
            string query = "UPDATE Animals SET Enclosure = @Enclosure, HealthStatus = @HealthStatus WHERE AnimalID = @AnimalID";

            using (var connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);


                command.Parameters.AddWithValue("@Enclosure", newLocation);
                command.Parameters.AddWithValue("@HealthStatus", newStatus);
                command.Parameters.AddWithValue("@AnimalID", animalId);

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    throw new Exception("Animal not found or no changes were made.");
                }
            }
        }


        public void UpdateDeletedAnimal(int animalId, string newLocation, string newStatus)
        {
            string query = "UPDATE DeletedAnimals SET Enclosure = @Enclosure, HealthStatus = @HealthStatus WHERE AnimalID = @AnimalID";

            using (var connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Enclosure", newLocation);
                command.Parameters.AddWithValue("@HealthStatus", newStatus);
                command.Parameters.AddWithValue("@AnimalID", animalId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }


        public string GetAnimalLocation(string animalName)
        {
            string query = "SELECT Enclosure FROM Animals WHERE Name = @Name";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", animalName);

                conn.Open();
                var result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : null;
            }
        }

        public string GetAnimalDiet(string animalName)
        {
            string query = "SELECT Diet FROM Animals WHERE Name = @Name";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", animalName);

                conn.Open();
                var result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : null;
            }
        }
    }
}
