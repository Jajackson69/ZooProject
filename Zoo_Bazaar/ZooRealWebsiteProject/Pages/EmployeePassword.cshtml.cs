using System.ComponentModel.DataAnnotations;
using BLL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ZooRealWebsiteProject.Pages
{
    public class EmployeePasswordModel : PageModel
    {
        private readonly IUserService _userService;

        [BindProperty]
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "New Password is required.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Confirm Password is required.")]
        [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        public EmployeePasswordModel(IUserService userService)
        {
            _userService = userService;
        }

        public IActionResult OnPostChangePassword()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                int employeeId = _userService.GetEmployeeIdByEmail(Email);
                if (employeeId > 0)
                {
                    _userService.UpdateEmployeePassword(employeeId, NewPassword);
                    return RedirectToPage("/Login"); // Redirect to a success page or another appropriate page
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Email not found.");
                }
            }
            catch (Exception ex)
            {
                // Handle any other errors, such as database exceptions
                ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
            }

            return Page();
        }
    }
}
