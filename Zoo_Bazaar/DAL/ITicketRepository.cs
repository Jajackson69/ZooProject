using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
     public interface ITicketRepository
    {
        DataTable GetTickets();
        DataTable GetRefunds();
        DataTable GetTicketsByCustomerId(int customerId);
        void RefundTicket(int ticketId, string refundReason);

        void PurchaseTicket(int customerId, string ticketNumber, DateTime issueDate, string description, decimal price);
    }
}
