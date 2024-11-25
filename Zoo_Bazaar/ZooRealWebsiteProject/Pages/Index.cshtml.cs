using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using ZooRealWebsiteProject.Models;
using BLL;

namespace ZooRealWebsiteProject.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly ITicketService _ticketService;


        [BindProperty]
        public PersonDTO PersonDTOModel { get; set; }

        public IndexModel(ILogger<IndexModel> logger, ITicketService ticketService)
        {
            _logger = logger;
            PersonDTOModel = new PersonDTO();
            _ticketService = ticketService;
        }

        public void OnGet()
        {

        }


        public IActionResult OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return RedirectToPage("Index");
            }
            else
            {
                //var user = GetUserByEmail(PersonDTOModel.Email); // need to do a method that gets the email

                //if (user == null || user.Password != PersonDTOModel.Password)
                //{
                //    ModelState.AddModelError("", "Invalid email or password.");
                //    return Page();
                //}

                //if (user.IsPasswordChangeRequired)
                //{
                //    return RedirectToPage("ChangePassword");
                //}
                List<Claim> claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Email, PersonDTOModel.Email),
                    new Claim("id", "1")
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                HttpContext.SignInAsync(new ClaimsPrincipal(claimsIdentity));

                return RedirectToPage("/Index");
            }
        }
    }
}
