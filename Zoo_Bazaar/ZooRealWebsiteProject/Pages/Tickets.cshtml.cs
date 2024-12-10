using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BLL;
using System;

namespace ZooRealWebsiteProject.Pages
{
    public class TicketsModel : PageModel
    {
        private readonly ITicketService _ticketService;
        private readonly IUserService _userService; // Needed to fetch CustomerId based on session

        public TicketsModel(ITicketService ticketService, IUserService userService)
        {
            _ticketService = ticketService;
            _userService = userService;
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
            // Check if the IssueDate is in the past
            if (IssueDate.Date < DateTime.Now.Date)
            {
                TempData["Error"] = "The selected issue date cannot be in the past.";
                return Page();
            }

            // Check if user is logged in via session
            string username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                TempData["Error"] = "Please log in to purchase tickets.";
                return RedirectToPage("/Login");
            }

            // Retrieve CustomerId from username using the UserService
            int customerId = _userService.GetCustomerIdByEmail(username);

            if (customerId <= 0)
            {
                TempData["Error"] = "Error retrieving user information.";
                return RedirectToPage("/Login");
            }

            // Call the ticket service to purchase the ticket
            _ticketService.PurchaseTicket(customerId, EventType, Quantity, IssueDate);

            TempData["Success"] = "Tickets purchased successfully!";
            return RedirectToPage("/Tickets");
        }
    }
}
