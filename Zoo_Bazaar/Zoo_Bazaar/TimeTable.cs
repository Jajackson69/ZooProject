using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using BLL;

namespace Zoo_Bazaar
{
    public partial class TimeTable : Form
    {
        private readonly IScheduleService _scheduleService;
        public TimeTable(IScheduleService scheduleService)
        {
            InitializeComponent();
            LoadEmployees();
            dataGridViewEmployees.SelectionChanged += dataGridViewEmployees_SelectionChanged;
            dataGridViewTimeTable.SelectionChanged += dataGridViewTimeTable_SelectionChanged;
            _scheduleService = scheduleService;
        }

        private void LoadEmployees()
        {
            DataTable schedule = _scheduleService.LoadEmployees();
            if (schedule.Rows.Count > 0) 
            {
                dataGridViewEmployees.DataSource = schedule;
            }
            else
            {
                MessageBox.Show("No Schedule Found");
                dataGridViewEmployees = null;
            }
        }

        private void LoadSchedule(int employeeId)
        {
            string query = "SELECT ScheduleID, DayOfWeek, StartTime, EndTime, TaskDescription FROM Schedule WHERE EmployeeID = @EmployeeID";

            using (SqlConnection conn = new SqlConnection("Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123;"))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable scheduleTable = new DataTable();
                    adapter.Fill(scheduleTable);

                    dataGridViewTimeTable.DataSource = scheduleTable;
                }
            }
        }

        private void TimeTable_Load(object sender, EventArgs e)
        {
            LoadEmployees();

            // Populate comboBoxDaysOfWeek with days of the week
            comboBoxDaysOfWeek.Items.AddRange(new string[]
            {
        "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
            });
        }



        private void buttonAddTime_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmployees.CurrentRow == null)
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            if (comboBoxDaysOfWeek.SelectedItem == null)
            {
                MessageBox.Show("Please select a day of the week.");
                return;
            }

            if (dateTimePickerStart.Value >= dateTimePickerEnd.Value)
            {
                MessageBox.Show("Start time must be earlier than end time.");
                return;
            }

            int employeeId = Convert.ToInt32(dataGridViewEmployees.CurrentRow.Cells["EmployeeID"].Value);
            string dayOfWeek = comboBoxDaysOfWeek.SelectedItem.ToString();
            TimeSpan startTime = dateTimePickerStart.Value.TimeOfDay;
            TimeSpan endTime = dateTimePickerEnd.Value.TimeOfDay;
            string taskDescription = textBoxTaskDescription.Text;

            string query = "INSERT INTO Schedule (EmployeeID, DayOfWeek, StartTime, EndTime, TaskDescription) " +
                           "VALUES (@EmployeeID, @DayOfWeek, @StartTime, @EndTime, @TaskDescription)";

            using (SqlConnection conn = new SqlConnection("Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123;"))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                    cmd.Parameters.AddWithValue("@DayOfWeek", dayOfWeek);
                    cmd.Parameters.AddWithValue("@StartTime", startTime);
                    cmd.Parameters.AddWithValue("@EndTime", endTime);
                    cmd.Parameters.AddWithValue("@TaskDescription", taskDescription);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Schedule added successfully!");

                    // Refresh the schedule
                    LoadSchedule(employeeId);
                }
            }
        }

        private void dataGridViewEmployees_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewEmployees.CurrentRow != null)
            {
                textBoxEmployeeName.Text = dataGridViewEmployees.CurrentRow.Cells["FullName"].Value.ToString();
                int employeeId = Convert.ToInt32(dataGridViewEmployees.CurrentRow.Cells["EmployeeID"].Value);
                LoadSchedule(employeeId);
            }
        }

        private void buttonUpdateTime_Click(object sender, EventArgs e)
        {
            if (dataGridViewTimeTable.CurrentRow == null)
            {
                MessageBox.Show("Please select a schedule entry to update.");
                return;
            }

            if (comboBoxDaysOfWeek.SelectedItem == null)
            {
                MessageBox.Show("Please select a day of the week.");
                return;
            }

            if (dateTimePickerStart.Value >= dateTimePickerEnd.Value)
            {
                MessageBox.Show("Start time must be earlier than end time.");
                return;
            }

            int scheduleId = Convert.ToInt32(dataGridViewTimeTable.CurrentRow.Cells["ScheduleID"].Value);
            string dayOfWeek = comboBoxDaysOfWeek.SelectedItem.ToString();
            TimeSpan startTime = dateTimePickerStart.Value.TimeOfDay;
            TimeSpan endTime = dateTimePickerEnd.Value.TimeOfDay;
            string taskDescription = textBoxTaskDescription.Text;

            string query = "UPDATE Schedule SET DayOfWeek = @DayOfWeek, StartTime = @StartTime, EndTime = @EndTime, TaskDescription = @TaskDescription WHERE ScheduleID = @ScheduleID";

            using (SqlConnection conn = new SqlConnection("Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123;"))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ScheduleID", scheduleId);
                    cmd.Parameters.AddWithValue("@DayOfWeek", dayOfWeek);
                    cmd.Parameters.AddWithValue("@StartTime", startTime);
                    cmd.Parameters.AddWithValue("@EndTime", endTime);
                    cmd.Parameters.AddWithValue("@TaskDescription", taskDescription);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Schedule updated successfully!");

                    // Refresh the schedule
                    int employeeId = Convert.ToInt32(dataGridViewEmployees.CurrentRow.Cells["EmployeeID"].Value);
                    LoadSchedule(employeeId);
                }
            }
        }

        private void buttonDeleteTime_Click(object sender, EventArgs e)
        {
            if (dataGridViewTimeTable.CurrentRow == null)
            {
                MessageBox.Show("Please select a schedule entry to delete.");
                return;
            }

            int scheduleId = Convert.ToInt32(dataGridViewTimeTable.CurrentRow.Cells["ScheduleID"].Value);

            string query = "DELETE FROM Schedule WHERE ScheduleID = @ScheduleID";

            using (SqlConnection conn = new SqlConnection("Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123;"))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ScheduleID", scheduleId);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Schedule deleted successfully!");

                    // Refresh the schedule
                    int employeeId = Convert.ToInt32(dataGridViewEmployees.CurrentRow.Cells["EmployeeID"].Value);
                    LoadSchedule(employeeId);
                }
            }
        }

        private void ButtonClear_Click(object sender, EventArgs e)
        {
            textBoxEmployeeName.Clear();
            comboBoxDaysOfWeek.SelectedIndex = -1;
            dateTimePickerStart.Value = DateTime.Now;
            dateTimePickerEnd.Value = DateTime.Now;
            textBoxTaskDescription.Clear();
            dataGridViewTimeTable.ClearSelection();
        }

        private void dataGridViewTimeTable_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewTimeTable.CurrentRow != null)
            {
                comboBoxDaysOfWeek.SelectedItem = dataGridViewTimeTable.CurrentRow.Cells["DayOfWeek"].Value.ToString();
                dateTimePickerStart.Value = DateTime.Parse(dataGridViewTimeTable.CurrentRow.Cells["StartTime"].Value.ToString());
                dateTimePickerEnd.Value = DateTime.Parse(dataGridViewTimeTable.CurrentRow.Cells["EndTime"].Value.ToString());
                textBoxTaskDescription.Text = dataGridViewTimeTable.CurrentRow.Cells["TaskDescription"].Value.ToString();
            }
        }
    }
}
