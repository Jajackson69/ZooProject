using BLL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace ZooRealWebsiteProject.Pages
{
    public class TicketHistoryModel : PageModel
    {
        private readonly ITicketService _ticketService;

        public DataTable Tickets { get; private set; }

        public TicketHistoryModel(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }
        public void OnGet()
        {
            if (User.Identity.IsAuthenticated)
            {
                int customerId = int.Parse(User.FindFirst("id").Value);
                Tickets = _ticketService.LoadTicketsByCustomer(customerId);
            }
            else
            {
                Tickets = new DataTable(); // No tickets for unauthenticated users
            }
        }
    }
}
