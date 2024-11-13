using BLL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shared;

namespace ZooRealWebsiteProject.Pages
{
    public class LoginModel : PageModel
    {
        private readonly IUserService _userService;

        public LoginModel(IUserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string LoginError { get; set; }

        public void OnGet()
        {
            // maybe clearing session could be added in here
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                LoginError = "Please enter both email and password.";
                return Page();
            }

            // Call the service to check credentials
            var loginStatus = _userService.CheckWebLogin(Email, Password);

            if (loginStatus == LoginStatus.Success)
            {
                // Redirect to the home page or user dashboard after successful login
                return RedirectToPage("/Index"); 
            }
            else
            {
                // Provide error feedback
                switch (loginStatus)
                {
                    case LoginStatus.UserNotFound:
                        LoginError = "User not found.";
                        break;
                    case LoginStatus.InvalidPassword:
                        LoginError = "Invalid password.";
                        break;
                    case LoginStatus.NotUser:
                        LoginError = "You don't have the required role to log in.";
                        break;
                    case LoginStatus.DatabaseError:
                        LoginError = "There was an error with the database.";
                        break;
                    default:
                        LoginError = "Login failed. Please try again.";
                        break;
                }
                return Page();
            }
        }
    }
}
