using BLL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shared;

namespace ZooRealWebsiteProject.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly IUserService _userService;

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        [BindProperty]
        public string ConfirmPassword { get; set; }

        [BindProperty]
        public string FirstName { get; set; }

        [BindProperty]
        public string LastName { get; set; }

        public string RegisterError { get; set; }

        public RegisterModel(IUserService userService)
        {
            _userService = userService;
        }

        public void OnGet()
        {
            // Any necessary setup on GET, such as preparing the view.
        }

        public IActionResult OnPost()
        {
            if (Password != ConfirmPassword)
            {
                RegisterError = "Passwords do not match!";
                return Page();
            }

            bool isRegistered = _userService.RegisterUser(Email, Password, FirstName, LastName, 4); // Assuming 4 is the user role ID

            if (isRegistered)
            {
                return RedirectToPage("/Login");
            }
            else
            {
                RegisterError = "Registration failed. Please try again.";
                return Page();
            }
        }
    }
}
