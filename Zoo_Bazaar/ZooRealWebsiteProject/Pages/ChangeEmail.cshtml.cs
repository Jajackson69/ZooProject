using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BLL;
using System;
using System.Text.RegularExpressions;

namespace ZooRealWebsiteProject.Pages
{
    public class ChangeEmailModel : PageModel
    {
        private readonly IUserService _userService;

        public ChangeEmailModel(IUserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public string NewEmail { get; set; }

        [BindProperty]
        public string ConfirmEmail { get; set; }

        public string FeedbackMessage { get; set; }

        public IActionResult OnGet()
        {
            // Ensure user is logged in
            string email = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToPage("/Login");
            }
            return Page();
        }

        public IActionResult OnPost(string NewEmail, string ConfirmEmail)
        {
            // Validate email inputs
            if (string.IsNullOrWhiteSpace(NewEmail) || string.IsNullOrWhiteSpace(ConfirmEmail))
            {
                FeedbackMessage = "Both email fields are required.";
                return Page();
            }

            if (NewEmail != ConfirmEmail)
            {
                FeedbackMessage = "Email and confirmation email do not match.";
                return Page();
            }

            // Email format validation
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(NewEmail, emailPattern))
            {
                FeedbackMessage = "Invalid email format.";
                return Page();
            }

            // Check if user is logged in and get their role and ID
            string currentEmail = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(currentEmail))
            {
                return RedirectToPage("/Login");
            }

            int roleId = _userService.GetRoleIdByEmail(currentEmail);

            try
            {
                if (roleId == 4) // For Customer
                {
                    int customerId = _userService.GetCustomerIdByEmail(currentEmail);
                    _userService.UpdateCustomerEmail(customerId, NewEmail);
                }
                else // For Employee
                {
                    int employeeId = _userService.GetEmployeeIdByEmail(currentEmail);
                    _userService.UpdateEmployeeEmail(employeeId, NewEmail);
                }

                // Update session and provide feedback
                HttpContext.Session.SetString("Username", NewEmail);
                FeedbackMessage = "Email updated successfully!";
                return RedirectToPage("/Profile");
            }
            catch (Exception ex)
            {
                FeedbackMessage = $"An error occurred: {ex.Message}";
                return Page();
            }
        }
    }
}
