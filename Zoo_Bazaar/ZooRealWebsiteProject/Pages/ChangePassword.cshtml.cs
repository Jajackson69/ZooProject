using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Text.RegularExpressions;
using BLL;

namespace ZooRealWebsiteProject.Pages
{
    public class ChangePasswordModel : PageModel
    {
        private readonly IUserService _userService;

        public string ErrorMessage { get; set; }
        public string SuccessMessage { get; set; }

        public ChangePasswordModel(IUserService userService)
        {
            _userService = userService;
        }

        public IActionResult OnPost(string CurrentPassword, string NewPassword, string ConfirmPassword)
        {
            string email = HttpContext.Session.GetString("Username");
            int roleId = _userService.GetRoleIdByEmail(email);

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToPage("/Login");
            }

            if (NewPassword != ConfirmPassword)
            {
                ErrorMessage = "New password and confirm password do not match.";
                return Page();
            }

            if (!IsValidPassword(NewPassword))
            {
                ErrorMessage = "Password must contain at least 1 special character, 1 uppercase letter, 1 lowercase letter, and 1 number.";
                return Page();
            }

            if (roleId == 4) // Check if RoleID is 4 (Employee)
            {
                try
                {
                    int employeeId = _userService.GetCustomerIdByEmail(email); // Use method for Customer
                    _userService.UpdateCustomerPassword(employeeId, NewPassword);
                    SuccessMessage = "Your password has been updated successfully.";
                }
                catch (Exception ex)
                {
                    ErrorMessage = $"An error occurred: {ex.Message}";
                }
            }
            else // For Customers
            {
                try
                {
                    int customerId = _userService.GetEmployeeIdByEmail(email); // Use method for Employee
                    _userService.UpdateEmployeePassword(customerId, NewPassword);
                    SuccessMessage = "Your password has been updated successfully.";
                }
                catch (Exception ex)
                {
                    ErrorMessage = $"An error occurred: {ex.Message}";
                }
            }

            return Page();
        }

        private bool IsValidPassword(string password)
        {
            // Regular expression for validating the password
            string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$";
            return Regex.IsMatch(password, pattern);
        }
    }
}
