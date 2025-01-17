using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Contracts;
using DAL;
using Shared;

namespace BLL
{
    public class ScheduleService : IScheduleService
    {
        private readonly IScheduleRepository _scheduleRepository;

        public ScheduleService(IScheduleRepository scheduleRepository)
        {
            _scheduleRepository = scheduleRepository;
        }

        public DataTable LoadEmployees()
        {
            return _scheduleRepository.LoadEmployees();
        }

        public DataTable LoadSchedule(int employeeId)
        {
            return _scheduleRepository.LoadSchedule(employeeId);
        }

        public void AddSchedule(int employeeId, string dayOfWeek, TimeSpan startTime, TimeSpan endTime, string taskDescription)
        {
            _scheduleRepository.AddSchedule(employeeId, dayOfWeek, startTime, endTime, taskDescription);
        }

        public void UpdateSchedule(int scheduleId, string dayOfWeek, TimeSpan startTime, TimeSpan endTime, string taskDescription)
        {
            _scheduleRepository.UpdateSchedule(scheduleId, dayOfWeek, startTime, endTime, taskDescription);
        }

        public void DeleteSchedule(int scheduleId)
        {
            _scheduleRepository.DeleteSchedule(scheduleId);
        }
        public DataTable LoadAllSchedules()
        {
            return _scheduleRepository.LoadAllSchedules();
        }

        public Shared.Contract GetContractByEmployeeId(int employeeId)
        {
            return _scheduleRepository.GetContractByEmployeeId(employeeId);
        }

        public void AddBulkSchedule(List<Schedule> schedules)
        {
            _scheduleRepository.AddBulkSchedule(schedules);
        }
        public void AddScheduleWeb(Schedules schedule)
        {
            if (HasConflict(schedule.EmployeeID, schedule.Date, schedule.StartTime, schedule.EndTime))
            {
                throw new Exception("Schedule conflict detected.");
            }
            _scheduleRepository.AddScheduleWeb(schedule);
        }

        public bool HasConflict(int employeeId, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            return _scheduleRepository.HasConflict(employeeId, date, startTime, endTime);
        }

        public List<Schedules> GetByDate(int employeeId, DateTime date)
        {
            return _scheduleRepository.GetByDate(employeeId, date);
        }
        public List<Schedules> GetShiftsByEmployee(int employeeId)
        {
            return _scheduleRepository.GetShiftsByEmployee(employeeId);
        }

    }
}
