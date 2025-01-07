using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Contracts;
using BLL;
using Shared;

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
            dataGridViewEmployees.SelectionChanged += dataGridViewEmployees_SelectionChanged;
            dataGridViewTimeTable.SelectionChanged += dataGridViewTimeTable_SelectionChanged;
        }

        private void LoadEmployees()
        {

            try
            {
                DataTable employees = _scheduleService.LoadEmployees();
                if (employees != null && employees.Rows.Count > 0)
                {
                    dataGridViewEmployees.AutoGenerateColumns = true;
                    dataGridViewEmployees.DataSource = employees;
                }
                else
                {
                    MessageBox.Show("No employees found.");
                    dataGridViewEmployees.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading employees: {ex.Message}");
            }
        }

        private void LoadSchedule(int employeeId)
        {
            try
            {
                DataTable schedule = _scheduleService.LoadSchedule(employeeId);
                if (schedule != null && schedule.Rows.Count > 0)
                {
                    dataGridViewTimeTable.AutoGenerateColumns = true;
                    dataGridViewTimeTable.DataSource = schedule;
                }
                else
                {
                    dataGridViewTimeTable.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading schedule: {ex.Message}");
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
            if (dataGridViewEmployees.CurrentRow == null || dataGridViewEmployees.CurrentRow.Cells["EmployeeID"] == null)
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            int employeeId = Convert.ToInt32(dataGridViewEmployees.CurrentRow.Cells["EmployeeID"].Value);
            Shared.Contract employeeContract = _scheduleService.GetContractByEmployeeId(employeeId);

            if (employeeContract == null)
            {
                MessageBox.Show("Contract details not found for the selected employee.");
                return;
            }

            List<Schedule> schedules = GenerateSchedule(employeeId, employeeContract.ContractType);

            try
            {
                _scheduleService.AddBulkSchedule(schedules);
                MessageBox.Show("Schedule generated and added successfully!");
                LoadSchedule(employeeId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating schedule: {ex.Message}");
            }
        }

        private void dataGridViewEmployees_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewEmployees.CurrentRow != null && dataGridViewEmployees.CurrentRow.Cells["EmployeeID"] != null)
            {
                textBoxEmployeeName.Text = dataGridViewEmployees.CurrentRow.Cells["FullName"].Value.ToString();
                int employeeId = Convert.ToInt32(dataGridViewEmployees.CurrentRow.Cells["EmployeeID"].Value);
                LoadSchedule(employeeId);
            }
            else
            {
                MessageBox.Show("No employee selected.");
            }
        }

        private void buttonUpdateTime_Click(object sender, EventArgs e)
        {
            if (dataGridViewTimeTable.CurrentRow == null || dataGridViewTimeTable.CurrentRow.Cells["ScheduleID"] == null)
            {
                MessageBox.Show("Please select a schedule entry to update.");
                return;
            }

            if (comboBoxDaysOfWeek.SelectedItem == null)
            {
                MessageBox.Show("Please select a day of the week.");
                return;
            }

            if (comboBoxShiftTime.SelectedItem == null)
            {
                MessageBox.Show("Please select a shift time.");
                return;
            }

            int scheduleId = Convert.ToInt32(dataGridViewTimeTable.CurrentRow.Cells["ScheduleID"].Value);
            string dayOfWeek = comboBoxDaysOfWeek.SelectedItem.ToString();
            string selectedShift = comboBoxShiftTime.SelectedItem.ToString();
            TimeSpan startTime;
            TimeSpan endTime;

            if (selectedShift.Contains("Morning"))
            {
                startTime = new TimeSpan(8, 0, 0); // 8 AM
                endTime = new TimeSpan(17, 0, 0);  // 5 PM
            }
            else
            {
                startTime = new TimeSpan(17, 0, 0); // 5 PM
                endTime = new TimeSpan(23, 0, 0);  // 11 PM
            }

            string taskDescription = textBoxTaskDescription.Text;

            try
            {
                _scheduleService.UpdateSchedule(scheduleId, dayOfWeek, startTime, endTime, taskDescription);
                MessageBox.Show("Schedule updated successfully!");

                // Refresh the schedule
                int employeeId = Convert.ToInt32(dataGridViewEmployees.CurrentRow.Cells["EmployeeID"].Value);
                LoadSchedule(employeeId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while updating the schedule: {ex.Message}");
            }
        }

        private void buttonDeleteTime_Click(object sender, EventArgs e)
        {
            if (dataGridViewTimeTable.CurrentRow == null || dataGridViewTimeTable.CurrentRow.Cells["ScheduleID"] == null)
            {
                MessageBox.Show("Please select a schedule entry to delete.");
                return;
            }

            // Get the ScheduleID
            int scheduleId = Convert.ToInt32(dataGridViewTimeTable.CurrentRow.Cells["ScheduleID"].Value);

            // Show confirmation message
            DialogResult dialogResult = MessageBox.Show(
                "By clicking OK, you are deleting the schedule. Note: This action removes the schedule 24 hours before the specified time. Do you want to proceed?",
                "Confirm Deletion",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning
            );

            if (dialogResult == DialogResult.OK)
            {
                try
                {
                    // Proceed with deletion
                    _scheduleService.DeleteSchedule(scheduleId);
                    MessageBox.Show("Schedule deleted successfully!");

                    // Refresh the schedule for the selected employee
                    if (dataGridViewEmployees.CurrentRow != null && dataGridViewEmployees.CurrentRow.Cells["EmployeeID"] != null)
                    {
                        int employeeId = Convert.ToInt32(dataGridViewEmployees.CurrentRow.Cells["EmployeeID"].Value);
                        LoadSchedule(employeeId);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while deleting the schedule: {ex.Message}");
                }
            }
        }

        private void ButtonClear_Click(object sender, EventArgs e)
        {
            textBoxEmployeeName.Clear();
            comboBoxDaysOfWeek.SelectedIndex = -1;
            comboBoxShiftTime.SelectedIndex = -1;
            textBoxTaskDescription.Clear();
            dataGridViewTimeTable.ClearSelection();
        }

        private void dataGridViewTimeTable_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewTimeTable.CurrentRow != null && dataGridViewTimeTable.CurrentRow.Cells["ScheduleID"] != null)
            {
                comboBoxDaysOfWeek.SelectedItem = dataGridViewTimeTable.CurrentRow.Cells["DayOfWeek"].Value.ToString();

                if (TimeSpan.TryParse(dataGridViewTimeTable.CurrentRow.Cells["StartTime"].Value.ToString(), out TimeSpan startTime) &&
                    TimeSpan.TryParse(dataGridViewTimeTable.CurrentRow.Cells["EndTime"].Value.ToString(), out TimeSpan endTime))
                {
                    if (startTime == new TimeSpan(8, 0, 0) && endTime == new TimeSpan(17, 0, 0))
                    {
                        comboBoxShiftTime.SelectedItem = "Morning (8 AM - 5 PM)";
                    }
                    else if (startTime == new TimeSpan(17, 0, 0) && endTime == new TimeSpan(23, 0, 0))
                    {
                        comboBoxShiftTime.SelectedItem = "Evening (5 PM - 11 PM)";
                    }
                }

                textBoxTaskDescription.Text = dataGridViewTimeTable.CurrentRow.Cells["TaskDescription"].Value.ToString();
            }
            else
            {
                ClearTimeTableSelection();
            }
        }
        private void ClearTimeTableSelection()
        {
            comboBoxDaysOfWeek.SelectedIndex = -1;
            comboBoxShiftTime.SelectedIndex = -1;
            textBoxTaskDescription.Clear();
        }

        private void TimeTableForm_Load(object sender, EventArgs e)
        {

        }


        // ALGORITHM FOR EMPLOYEE SCHEDULE


        private List<Schedule> GenerateSchedule(int employeeId, string contractType)
        {
            List<Schedule> schedules = new List<Schedule>();
            int weeklyHours = contractType == "FullTime" ? 40 : 16;
            int shiftsPerWeek = weeklyHours / 8; // Each shift is 8 hours.
            bool wasLastShiftEvening = false;
            DateTime today = DateTime.Now;
            int daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);

            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime date = new DateTime(today.Year, today.Month, day);
                string dayOfWeek = date.DayOfWeek.ToString();

                if (shiftsPerWeek == 0) break;

                TimeSpan startTime, endTime;
                if (!wasLastShiftEvening)
                {
                    startTime = new TimeSpan(8, 0, 0); // Morning
                    endTime = new TimeSpan(17, 0, 0);
                    wasLastShiftEvening = true;
                }
                else
                {
                    startTime = new TimeSpan(17, 0, 0); // Evening
                    endTime = new TimeSpan(23, 0, 0);
                    wasLastShiftEvening = false;
                }

                schedules.Add(new Schedule
                {
                    EmployeeID = employeeId,
                    DayOfWeek = dayOfWeek,
                    StartTime = startTime,
                    EndTime = endTime,
                    TaskDescription = "Auto-generated schedule"
                });

                shiftsPerWeek--;
            }

            return schedules;
        }

    }
}
