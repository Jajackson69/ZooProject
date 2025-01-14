using BLL;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System;
using Shared;
using System.Reflection.Metadata;

namespace ZooRealWebsiteProject.Pages
{
    public class ProfileModel : PageModel
    {
        private readonly IUserService _userService;

        // Variables to hold customer information
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public string Password { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }

        public DateTime DateCreated { get; set; }

        // Constructor to inject the IUserService
        public ProfileModel(IUserService userService)
        {
            _userService = userService;
        }

        public IActionResult OnGet()
        {
            // Retrieve the email and role from the session
            string email = HttpContext.Session.GetString("Username");
            int? roleId = HttpContext.Session.GetInt32("RoleID");

            if (string.IsNullOrEmpty(email) || !roleId.HasValue)
            {
                // If the email or roleId is not found in the session, redirect to login
                return RedirectToPage("/Login");
            }

            // Call the combined method to get user data by email
           _userService.GetUserByEmail(email, out int userId, out string fullName, out string emailAddress, out string password, out int retrievedRoleId, out DateTime dateCreated);

            if (userId == -1)
            {
                return NotFound(); // If no matching user data is found
            }

            // Assign the retrieved data to the properties
            UserId = userId;
            FullName = fullName;
            EmailAddress = emailAddress;
            Password = password;
            RoleId = retrievedRoleId;
            RoleName = _userService.GetRoleNameById(retrievedRoleId);
            DateCreated = dateCreated;

            return Page(); // Return the profile page with the data
        }

    }
}
