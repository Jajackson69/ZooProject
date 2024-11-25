using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BLL;
using System.Data;

namespace ZooRealWebsiteProject.Pages
{
    public class TicketHistoryModel : PageModel
    {
        private readonly ITicketService _ticketService;
        private readonly IUserService _userService; // Needed to fetch CustomerId based on session

        public DataTable Tickets { get; private set; }

        public TicketHistoryModel(ITicketService ticketService, IUserService userService)
        {
            _ticketService = ticketService;
            _userService = userService;
        }

        public void OnGet()
        {
            // Check if the user is logged in via session
            string username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                // If the user is not logged in, show an empty ticket list
                TempData["Error"] = "Please log in to view your ticket history.";
                Tickets = new DataTable();
                return;
            }

            // Retrieve CustomerId using the username
            int customerId = _userService.GetCustomerIdByEmail(username);

            if (customerId > 0)
            {
                // Load the tickets for the customer
                Tickets = _ticketService.LoadTicketsByCustomer(customerId);
            }
            else
            {
                TempData["Error"] = "Unable to retrieve your ticket history.";
                Tickets = new DataTable();
            }
        }
    }
}
