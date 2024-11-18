using System;
using System.Collections.Generic;
using System.Data;
using DAL;

namespace BLL
{
    public class ScheduleService : IScheduleService
    {
        private readonly IScheduleRepository _ScheduleRepository;
        public DataTable LoadEmployees()
        { 
            return _ScheduleRepository.LoadEmployees();
        }

    }
}
