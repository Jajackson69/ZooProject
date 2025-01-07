using System;
using System.Data;
using System.Data.SqlClient;
using Shared;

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

        public DataTable LoadSchedule(int employeeId)
        {
            string query = "SELECT ScheduleID, DayOfWeek, StartTime, EndTime, TaskDescription FROM Schedule WHERE EmployeeID = @EmployeeID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable scheduleTable = new DataTable();
                conn.Open();
                adapter.Fill(scheduleTable);
                return scheduleTable;
            }
        }

        public void AddSchedule(int employeeId, string dayOfWeek, TimeSpan startTime, TimeSpan endTime, string taskDescription)
        {
            string query = "INSERT INTO Schedule (EmployeeID, DayOfWeek, StartTime, EndTime, TaskDescription) " +
                           "VALUES (@EmployeeID, @DayOfWeek, @StartTime, @EndTime, @TaskDescription)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                cmd.Parameters.AddWithValue("@DayOfWeek", dayOfWeek);
                cmd.Parameters.AddWithValue("@StartTime", startTime);
                cmd.Parameters.AddWithValue("@EndTime", endTime);
                cmd.Parameters.AddWithValue("@TaskDescription", taskDescription);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateSchedule(int scheduleId, string dayOfWeek, TimeSpan startTime, TimeSpan endTime, string taskDescription)
        {
            string query = "UPDATE Schedule SET DayOfWeek = @DayOfWeek, StartTime = @StartTime, EndTime = @EndTime, TaskDescription = @TaskDescription WHERE ScheduleID = @ScheduleID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ScheduleID", scheduleId);
                cmd.Parameters.AddWithValue("@DayOfWeek", dayOfWeek);
                cmd.Parameters.AddWithValue("@StartTime", startTime);
                cmd.Parameters.AddWithValue("@EndTime", endTime);
                cmd.Parameters.AddWithValue("@TaskDescription", taskDescription);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteSchedule(int scheduleId)
        {
            string query = "DELETE FROM Schedule WHERE ScheduleID = @ScheduleID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ScheduleID", scheduleId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable LoadAllSchedules()
        {
            string query = "SELECT ScheduleID, EmployeeID, DayOfWeek, StartTime, EndTime, TaskDescription FROM Schedule";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable scheduleTable = new DataTable();
                conn.Open();
                adapter.Fill(scheduleTable);
                return scheduleTable;
            }
        }

        public Contract GetContractByEmployeeId(int employeeId)
        {
            string query = "SELECT EmployeeID, FullName, ContractType FROM Contract WHERE EmployeeID = @EmployeeID";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Contract
                        {
                            EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
                            FullName = reader["FullName"].ToString(),
                            ContractType = reader["ContractType"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public void AddBulkSchedule(List<Schedule> schedules)
        {
            string query = "INSERT INTO Schedule (EmployeeID, DayOfWeek, StartTime, EndTime, TaskDescription) " +
                           "VALUES (@EmployeeID, @DayOfWeek, @StartTime, @EndTime, @TaskDescription)";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                foreach (var schedule in schedules)
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@EmployeeID", schedule.EmployeeID);
                    cmd.Parameters.AddWithValue("@DayOfWeek", schedule.DayOfWeek);
                    cmd.Parameters.AddWithValue("@StartTime", schedule.StartTime);
                    cmd.Parameters.AddWithValue("@EndTime", schedule.EndTime);
                    cmd.Parameters.AddWithValue("@TaskDescription", schedule.TaskDescription);
                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
}
