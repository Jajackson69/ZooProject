using System;
using System.Data;
using System.Windows.Forms;
using BLL;

namespace Zoo_Bazaar
{
    public partial class TimeTableForm : Form
    {
        private readonly IScheduleService _scheduleService;

        public TimeTableForm(IScheduleService scheduleService)
        {
            InitializeComponent();
            _scheduleService = scheduleService;
            LoadEmployees();
            LoadAllSchedules();
        }

        // Handle selection change in the EmployeeDataGridView
        private void dataGridViewEmployees_SelectionChanged(object sender, EventArgs e)
        {
            // Ensure there's a selected row
            if (dataGridViewEmployees.CurrentRow != null)
            {
                // Check if the "EmployeeID" column exists before accessing it
                if (dataGridViewEmployees.Columns.Contains("EmployeeID"))
                {
                    // Safely retrieve EmployeeID value
                    int employeeId;
                    if (int.TryParse(dataGridViewEmployees.CurrentRow.Cells["EmployeeID"].Value.ToString(), out employeeId))
                    {
                        // Retrieve employee name
                        textBoxEmployeeName.Text = dataGridViewEmployees.CurrentRow.Cells["FullName"].Value.ToString();

                        // Load the specific employee's schedule
                        LoadSchedule(employeeId);
                    }
                    else
                    {
                        MessageBox.Show("Invalid EmployeeID value.");
                    }
                }
                else
                {
                    MessageBox.Show("EmployeeID column not found.");
                }
            }
        }


        // Load employees into the EmployeeDataGridView
        private void LoadEmployees()
        {
            DataTable employees = _scheduleService.LoadEmployees();

            if (employees.Rows.Count > 0)
            {
                dataGridViewEmployees.DataSource = employees;
            }
            else
            {
                MessageBox.Show("No employees found.");
                dataGridViewEmployees.DataSource = null;
            }
        }

        // This is the method that loads all schedules (can be used to show all schedules in a general overview)
        private void LoadAllSchedules()
        {
            _scheduleService.LoadAllSchedules();
        }

        // Load the schedule of the selected employee
        private void LoadSchedule(int employeeId)
        {
            // Call the service to get the schedule data for this specific employee
            DataTable schedule = _scheduleService.LoadSchedule(employeeId);

            if (schedule.Rows.Count > 0)
            {
                // Bind the specific employee's schedule to the timetable grid
                dataGridViewTimeTable.DataSource = schedule;
            }
            else
            {
                MessageBox.Show("No schedule found for the selected employee.");
                dataGridViewTimeTable.DataSource = null; // Clear the schedule grid if no data is found
            }
        }


        // Form load event to populate combobox and employees
        private void TimeTable_Load(object sender, EventArgs e)
        {
            LoadEmployees();

            // Populate comboBoxDaysOfWeek with days of the week
            comboBoxDaysOfWeek.Items.AddRange(new string[]
            {
                "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
            });
        }

        // Add a schedule for the selected employee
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

            // Collect data
            int employeeId = Convert.ToInt32(dataGridViewEmployees.CurrentRow.Cells["EmployeeID"].Value);
            string dayOfWeek = comboBoxDaysOfWeek.SelectedItem.ToString();
            TimeSpan startTime = dateTimePickerStart.Value.TimeOfDay;
            TimeSpan endTime = dateTimePickerEnd.Value.TimeOfDay;
            string taskDescription = textBoxTaskDescription.Text;

            try
            {
                // Call the DAL method to add the schedule
                _scheduleService.AddSchedule(employeeId, dayOfWeek, startTime, endTime, taskDescription);

                MessageBox.Show("Schedule added successfully!");

                // Refresh the schedule to reflect changes
                LoadSchedule(employeeId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding schedule: {ex.Message}");
            }
        }

        // Update an existing schedule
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

            // Collect the data to be updated
            int scheduleId = Convert.ToInt32(dataGridViewTimeTable.CurrentRow.Cells["ScheduleID"].Value);
            string dayOfWeek = comboBoxDaysOfWeek.SelectedItem.ToString();
            TimeSpan startTime = dateTimePickerStart.Value.TimeOfDay;
            TimeSpan endTime = dateTimePickerEnd.Value.TimeOfDay;
            string taskDescription = textBoxTaskDescription.Text;

            try
            {
                // Call the DAL method to update the schedule
                _scheduleService.UpdateSchedule(scheduleId, dayOfWeek, startTime, endTime, taskDescription);

                MessageBox.Show("Schedule updated successfully!");

                // Refresh the schedule data
                int employeeId = Convert.ToInt32(dataGridViewEmployees.CurrentRow.Cells["EmployeeID"].Value);
                LoadSchedule(employeeId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating schedule: {ex.Message}");
            }
        }

        // Delete a selected schedule entry
        private void buttonDeleteTime_Click(object sender, EventArgs e)
        {
            // Check if a schedule entry is selected
            if (dataGridViewTimeTable.CurrentRow == null)
            {
                MessageBox.Show("Please select a schedule entry to delete.");
                return;
            }

            int scheduleId = Convert.ToInt32(dataGridViewTimeTable.CurrentRow.Cells["ScheduleID"].Value);

            try
            {
                // Call the DAL method to delete the schedule
                _scheduleService.DeleteSchedule(scheduleId);

                MessageBox.Show("Schedule deleted successfully!");

                // Refresh the schedule data
                int employeeId = Convert.ToInt32(dataGridViewEmployees.CurrentRow.Cells["EmployeeID"].Value);
                LoadSchedule(employeeId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting schedule: {ex.Message}");
            }
        }

        // Clear the form controls
        private void ButtonClear_Click(object sender, EventArgs e)
        {
            textBoxEmployeeName.Clear();
            comboBoxDaysOfWeek.SelectedIndex = -1;
            dateTimePickerStart.Value = DateTime.Now;
            dateTimePickerEnd.Value = DateTime.Now;
            textBoxTaskDescription.Clear();
            dataGridViewTimeTable.ClearSelection();
        }

        // Handle selection change in the schedule dataGridView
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
