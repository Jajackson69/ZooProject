using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BLL;

namespace ZooRealWebsiteProject.Pages
{
    public class TicketsModel : PageModel
    {
        private readonly ITicketService _ticketService;

        public TicketsModel(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        [BindProperty]
        public string EventType { get; set; }
        [BindProperty]
        public int Quantity { get; set; }

        [BindProperty]
        public DateTime IssueDate { get; set; }
        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (User.Identity.IsAuthenticated)
            {
                int customerId = int.Parse(User.FindFirst("id").Value);

                _ticketService.PurchaseTicket(customerId, EventType, Quantity, IssueDate);

                TempData["Success"] = "Tickets purchased successfully!";
                return RedirectToPage("/Tickets");
            }

            TempData["Error"] = "Please log in to purchase tickets.";
            return Page();
        }

        private int GetCustomerIdByEmail(string email)
        {
            
            return 1;
        }
    }
}
