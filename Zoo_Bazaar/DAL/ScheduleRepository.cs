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
            string query = "UPDATE Schedules SET StartTime = @StartTime, EndTime = @EndTime, TaskDescription = @TaskDescription WHERE ScheduleID = @ScheduleID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ScheduleID", scheduleId);
                cmd.Parameters.AddWithValue("@StartTime", startTime);
                cmd.Parameters.AddWithValue("@EndTime", endTime);
                cmd.Parameters.AddWithValue("@TaskDescription", taskDescription);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteSchedule(int scheduleId)
        {
            string query = "DELETE FROM Schedules WHERE ScheduleID = @ScheduleID";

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
            string query = @"SELECT EmployeeID, FullName, ContractType 
                     FROM Contract WHERE EmployeeID = @EmployeeID";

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
                            EmployeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                            FullName = reader.GetString(reader.GetOrdinal("FullName")),
                            ContractType = reader.GetString(reader.GetOrdinal("ContractType"))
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
        public void AddScheduleWeb(Schedules schedule)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Schedules (EmployeeID, TaskDescription, Date, StartTime, EndTime, CreatedAt)
                        VALUES (@EmployeeID, @TaskDescription, @Date, @StartTime, @EndTime, @CreatedAt)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", schedule.EmployeeID);
                cmd.Parameters.AddWithValue("@TaskDescription", schedule.TaskDescription);
                cmd.Parameters.AddWithValue("@Date", schedule.Date);
                cmd.Parameters.AddWithValue("@StartTime", schedule.StartTime);
                cmd.Parameters.AddWithValue("@EndTime", schedule.EndTime);
                cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public bool HasConflict(int employeeId, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT COUNT(*) FROM Schedules
                        WHERE EmployeeID = @EmployeeID 
                        AND Date = @Date 
                        AND ((StartTime BETWEEN @StartTime AND @EndTime) 
                             OR (EndTime BETWEEN @StartTime AND @EndTime) 
                             OR (@StartTime BETWEEN StartTime AND EndTime))";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                cmd.Parameters.AddWithValue("@Date", date);
                cmd.Parameters.AddWithValue("@StartTime", startTime);
                cmd.Parameters.AddWithValue("@EndTime", endTime);

                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public List<Schedules> GetByDate(int employeeId, DateTime date)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT * FROM Schedules WHERE EmployeeID = @EmployeeID AND Date = @Date";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                cmd.Parameters.AddWithValue("@Date", date);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                List<Schedules> schedules = new List<Schedules>();

                while (reader.Read())
                {
                    schedules.Add(new Schedules
                    {
                        ScheduleID = reader.GetInt32(reader.GetOrdinal("ScheduleID")),
                        EmployeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                        TaskDescription = reader.GetString(reader.GetOrdinal("TaskDescription")),
                        Date = reader.GetDateTime(reader.GetOrdinal("Date")),
                        StartTime = reader.GetTimeSpan(reader.GetOrdinal("StartTime")),
                        EndTime = reader.GetTimeSpan(reader.GetOrdinal("EndTime")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                    });
                }

                return schedules;
            }
        }
        public List<Schedules> GetShiftsByEmployee(int employeeId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT ScheduleID, EmployeeID, TaskDescription, Date, StartTime, EndTime, CreatedAt
                         FROM Schedules WHERE EmployeeID = @EmployeeID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                List<Schedules> shifts = new List<Schedules>();

                while (reader.Read())
                {
                    shifts.Add(new Schedules
                    {
                        ScheduleID = reader.GetInt32(reader.GetOrdinal("ScheduleID")),
                        EmployeeID = reader.GetInt32(reader.GetOrdinal("EmployeeID")),
                        TaskDescription = reader.GetString(reader.GetOrdinal("TaskDescription")),
                        Date = reader.GetDateTime(reader.GetOrdinal("Date")),
                        StartTime = reader.GetTimeSpan(reader.GetOrdinal("StartTime")),
                        EndTime = reader.GetTimeSpan(reader.GetOrdinal("EndTime")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                    });
                }

                return shifts;
            }
        }
    }
}
