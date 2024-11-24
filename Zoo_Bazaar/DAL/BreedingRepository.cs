using Azure;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;

namespace DAL
{
    public class BreedingRepository : IBreedingRepository
    {
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123";
        public DataTable GetDistinctSpecies()
        {
            string query = "SELECT DISTINCT Species FROM Animals ORDER BY Species";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();

                conn.Open();
                adapter.Fill(dataTable);
                return dataTable; // Return a DataTable containing distinct species
            }
        }

        public DataTable ShowChildren()
        {
            string query = "SELECT * FROM AnimalParents";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();

                conn.Open();
                adapter.Fill(dataTable);  // Fill the DataTable with the result of the query

                return dataTable;  // Return the filled DataTable
            }
        }

        public DataTable GetMaleAnimalsBySpecies(string species)
        {
            // Modify the query to include an age filter (age > 4 years)
            string query = @"
        SELECT AnimalID, Name, Age, Species, Gender, HealthStatus, Enclosure, DateOfBirth, Diet, EntryDate, ReasonForEntry 
        FROM Animals 
        WHERE Species = @Species 
        AND Gender = 'Male'
        AND DATEDIFF(YEAR, DateOfBirth, GETDATE()) > 3";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Species", species);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();

                conn.Open();
                adapter.Fill(dataTable);
                return dataTable; // Return male animals older than 4 years for the specified species
            }
        }


        // Method to get female animals for a selected species
        public DataTable GetFemaleAnimalsBySpecies(string species)
        {
            // Modify the query to include an age filter (age > 4 years)
            string query = @"
        SELECT AnimalID, Name, Age, Species, Gender, HealthStatus, Enclosure, DateOfBirth, Diet, EntryDate, ReasonForEntry 
        FROM Animals 
        WHERE Species = @Species 
        AND Gender = 'Female'
        AND DATEDIFF(YEAR, DateOfBirth, GETDATE()) > 3";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Species", species);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();

                conn.Open();
                adapter.Fill(dataTable);
                return dataTable; // Return female animals older than 4 years for the specified species
            }
        }

        public void InsertParentChildRelationship(int parent1Id, int parent2Id, string parent1Name, string parent2Name, int childId, string childName)
        {
            string query = "INSERT INTO AnimalParents (Parent1ID, Parent2ID, Parent1Name, Parent2Name, ChildID, ChildName) " +
                           "VALUES (@Parent1ID, @Parent2ID, @Parent1Name, @Parent2Name, @ChildID, @ChildName)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Parent1ID", parent1Id);
                cmd.Parameters.AddWithValue("@Parent2ID", parent2Id);
                cmd.Parameters.AddWithValue("@Parent1Name", parent1Name);
                cmd.Parameters.AddWithValue("@Parent2Name", parent2Name);
                cmd.Parameters.AddWithValue("@ChildID", childId);
                cmd.Parameters.AddWithValue("@ChildName", childName);

                conn.Open();
                cmd.ExecuteNonQuery(); // Execute the insertion without returning anything
            }
        }
        public int InsertNewAnimal(string childName, string species, int age, string gender, string healthStatus, string enclosure, string diet, DateTime dateOfBirth, DateTime entryDate, string reasonForEntry)
        {
            string insertQuery = @"INSERT INTO Animals 
                                  (Name, Species, Age, Gender, HealthStatus, Enclosure, DateOfBirth, Diet, EntryDate, ReasonForEntry) 
                                  OUTPUT INSERTED.AnimalID
                                  VALUES (@Name, @Species, @Age, @Gender, @HealthStatus, @Enclosure, @DateOfBirth, @Diet, @EntryDate, @ReasonForEntry)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(insertQuery, conn);
                cmd.Parameters.AddWithValue("@Name", childName);
                cmd.Parameters.AddWithValue("@Species", species);
                cmd.Parameters.AddWithValue("@Age", age);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@HealthStatus", healthStatus);
                cmd.Parameters.AddWithValue("@Enclosure", enclosure);
                cmd.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
                cmd.Parameters.AddWithValue("@Diet", diet);
                cmd.Parameters.AddWithValue("@EntryDate", entryDate);
                cmd.Parameters.AddWithValue("@ReasonForEntry", reasonForEntry);
                try
                {
                    conn.Open();
                    int childId = (int)cmd.ExecuteScalar();
                    return childId;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error inserting new animal: " + ex.Message);
                }
            }
        }

    }
}