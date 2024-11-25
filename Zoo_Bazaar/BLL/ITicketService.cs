using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
namespace BLL
{
    public interface ITicketService
    {
        DataTable LoadTickets();
        DataTable LoadRefunds();
        void RefundTicket(int ticketId, string refundReason);

        DataTable LoadTicketsByCustomer(int customerId);
        void PurchaseTicket(int customerId, string eventType, int quantity, DateTime issueDate);
    }
}
