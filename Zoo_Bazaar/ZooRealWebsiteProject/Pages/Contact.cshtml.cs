using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shared;

namespace ZooRealWebsiteProject.Pages
{
    public class ContactModel : PageModel
    {
        [BindProperty]
        public Contact Contact { get; set; }

        public IActionResult OnGet()
        {
            // Initialize the Contact property
            Contact = new Contact();
            return Page();
        }

        public IActionResult OnPost()
        {
            if (ModelState.IsValid)
            {
                // Process the form submission
                TempData["Message"] = "Your message has been sent!";
                return RedirectToPage();
            }

            return Page();
        }
    }
}
