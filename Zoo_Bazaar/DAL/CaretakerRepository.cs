using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class CaretakerRepository : ICaretakerRepository
    {
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123";
        public DataTable LoadCaretakers()
        {
            string query = "SELECT e.EmployeeID, e.FullName, e.Gender, e.PhoneNumber, e.Email, e.EmergencyContactPhoneNumber " +
                           "FROM Employees e " +
                           "INNER JOIN Roles r ON e.RoleID = r.RoleID " +
                           "WHERE r.RoleName = 'Caretaker'";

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
        public bool AssignAnimalToCaretaker(int animalId, int caretakerId, DateTime assignedDate)
        {
            string query = "INSERT INTO AnimalCaretakers (AnimalID, CaretakerID, AssignedDate) " +
                           "VALUES (@AnimalID, @CaretakerID, @AssignedDate)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);

                
                cmd.Parameters.AddWithValue("@AnimalID", animalId);
                cmd.Parameters.AddWithValue("@CaretakerID", caretakerId);
                cmd.Parameters.AddWithValue("@AssignedDate", assignedDate);

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0; 
                }
                catch (SqlException ex)
                {
                    
                    Console.WriteLine("Error assigning animal to caretaker: " + ex.Message);
                    return false;
                }
            }
        }
        public DataTable LoadAnimalCaretakersRelation()
        {
            string query = @"
        SELECT ac.AnimalCaretakerID, a.AnimalID, e.EmployeeID AS CaretakerID, a.Name AS AnimalName, e.FullName AS CaretakerName, FORMAT(ac.AssignedDate, 'dd/MM/yyyy') AS AssignedDate 
        FROM AnimalCaretakers ac
        INNER JOIN Animals a ON ac.AnimalID = a.AnimalID
        INNER JOIN Employees e ON ac.CaretakerID = e.EmployeeID";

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

        public DataTable LoadDeletedAnimalCaretakersRelation()
        {
            string query = @"
        SELECT dac.AnimalCaretakerID, a.AnimalID, e.EmployeeID AS CaretakerID, a.Name AS AnimalName, e.FullName AS CaretakerName, FORMAT(dac.AssignedDate, 'dd//MM/yyyy') AS AssignedDate,  FORMAT(dac.DeletionDate, 'dd/MM/yyyy') AS DeletionDate, dac.DeletionReason
        FROM DeletedAnimalCaretakers dac
        INNER JOIN Animals a ON dac.AnimalID = a.AnimalID
        INNER JOIN Employees e ON dac.CaretakerID = e.EmployeeID";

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


        public void DeleteAnimalCaretakerRelation(int animalId, int caretakerId, string deletionReason)
        {
            string insertQuery = @"
        INSERT INTO DeletedAnimalCaretakers (AnimalID, CaretakerID, FORMAT(AssignedDate, 'dd/MM/yyyy') AS AssignedDate, FORMAT(DeletionDate, 'dd//MM/yyyy') AS DeletionDate, DeletionReason)
        SELECT AnimalID, CaretakerID, AssignedDate, GETDATE(), @DeletionReason
        FROM AnimalCaretakers
        WHERE AnimalID = @AnimalID AND CaretakerID = @CaretakerID";

            string deleteQuery = "DELETE FROM AnimalCaretakers WHERE AnimalID = @AnimalID AND CaretakerID = @CaretakerID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Step 1: Insert the relationship into DeletedAnimalCaretakers table
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn, transaction))
                        {
                            insertCmd.Parameters.AddWithValue("@AnimalID", animalId);
                            insertCmd.Parameters.AddWithValue("@CaretakerID", caretakerId);
                            insertCmd.Parameters.AddWithValue("@DeletionReason", deletionReason);
                            insertCmd.ExecuteNonQuery();
                        }

                        // Step 2: Delete the relationship from AnimalCaretakers table
                        using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn, transaction))
                        {
                            deleteCmd.Parameters.AddWithValue("@AnimalID", animalId);
                            deleteCmd.Parameters.AddWithValue("@CaretakerID", caretakerId);
                            deleteCmd.ExecuteNonQuery();
                        }

                        // Commit the transaction
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        // Rollback the transaction in case of an error
                        transaction.Rollback();
                        Console.WriteLine("An error occurred while transferring animal-caretaker data.");
                        Console.WriteLine("Error Message: " + ex.Message);
                        Console.WriteLine("Stack Trace: " + ex.StackTrace);
                        throw new Exception("An error occurred while moving the animal-caretaker relation to DeletedAnimalCaretakers.", ex);
                    }
                }
            }
        }

    }
}
