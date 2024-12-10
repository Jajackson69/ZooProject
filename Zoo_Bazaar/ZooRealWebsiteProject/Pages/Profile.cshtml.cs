using BLL;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ZooRealWebsiteProject.Pages
{
    public class ProfileModel : PageModel
    {
        private readonly IUserService _userService;

        // Variables to hold customer information
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public string Password { get; set; }
        public int RoleId { get; set; }
        public DateTime DateCreated { get; set; }

        // Constructor to inject the IUserService
        public ProfileModel(IUserService userService)
        {
            _userService = userService;
        }

        // OnGet method to load user profile
        public IActionResult OnGet()
        {
            // Retrieve the email from the session
            string email = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(email))
            {
                // If the email is not found in the session, redirect to login
                return RedirectToPage("/Login");
            }

            // Call the service method to get customer data by email
            _userService.GetCustomerByEmail(email, out int customerId, out string fullName, out string emailAddress, out string password, out int roleId, out DateTime dateCreated);

            if (customerId == -1)
            {
                return NotFound(); // If no customer data is found
            }

            // Assign the retrieved data to the properties
            CustomerId = customerId;
            FullName = fullName;
            EmailAddress = emailAddress;
            Password = password;
            RoleId = roleId;
            DateCreated = dateCreated;

            return Page(); // Return the profile page with the data
        }
    }
}
