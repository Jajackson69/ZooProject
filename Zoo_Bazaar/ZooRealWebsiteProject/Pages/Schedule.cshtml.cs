using BLL;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Shared;
using System;
using System.Collections.Generic;

namespace ZooRealWebsiteProject.Pages
{
    public class ScheduleModel : PageModel
    {
        [BindProperty]
        public DateTime SelectedDate { get; set; }

        [BindProperty]
        public string SelectedShift { get; set; }

        [BindProperty]
        public string TaskDescription { get; set; }

        public List<Schedules> Schedules { get; set; } = new List<Schedules>();

        private readonly IScheduleService _scheduleService;
        private readonly IUserService _userService;

        public string ErrorMessage { get; set; }

        public ScheduleModel(IScheduleService scheduleService, IUserService userService)
        {
            _scheduleService = scheduleService;
            _userService = userService;
        }

        public IActionResult OnGet()
        {
            string email = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToPage("/Login");
            }

            try
            {
                int employeeId = _userService.GetEmployeeIdByEmail(email);

                Schedules = _scheduleService.GetShiftsByEmployee(employeeId);

                Schedules.Sort((x, y) => DateTime.Compare(x.Date, y.Date));
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred while loading schedules: {ex.Message}";
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            string email = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToPage("/Login");
            }

            try
            {
                int employeeId = _userService.GetEmployeeIdByEmail(email);

                TimeSpan startTime;
                TimeSpan endTime;

                switch (SelectedShift)
                {
                    case "Morning":
                        startTime = TimeSpan.Parse("12:00:00");
                        endTime = TimeSpan.Parse("20:00:00");
                        break;
                    case "Evening":
                        startTime = TimeSpan.Parse("16:00:00");
                        endTime = TimeSpan.Parse("00:00:00");
                        break;
                    default:
                        ModelState.AddModelError("", "Please select a valid shift.");
                        return Page();
                }

                var schedule = new Schedules
                {
                    EmployeeID = employeeId,
                    Date = SelectedDate,
                    StartTime = startTime,
                    EndTime = endTime,
                    TaskDescription = TaskDescription
                };

                _scheduleService.AddScheduleWeb(schedule);
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
                return Page();
            }
        }

        public IActionResult OnPostDelete(int scheduleId)
        {
            try
            {
                _scheduleService.DeleteSchedule(scheduleId);
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred: {ex.Message}";
                return Page();
            }
        }
    }
}
