using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public interface IScheduleRepository
    {
        DataTable LoadEmployees();
        DataTable LoadSchedule(int employeeId);
        void AddSchedule(int employeeId, string dayOfWeek, TimeSpan startTime, TimeSpan endTime, string taskDescription);
        void UpdateSchedule(int scheduleId, string dayOfWeek, TimeSpan startTime, TimeSpan endTime, string taskDescription);
        void DeleteSchedule(int scheduleId);
        DataTable LoadAllSchedules();

    }
}
