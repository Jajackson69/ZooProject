using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;

        public TicketService(ITicketRepository ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        public DataTable LoadTickets()
        {
            return _ticketRepository.GetTickets();
        }

        public DataTable LoadRefunds()
        {
            return _ticketRepository.GetRefunds();
        }

        public DataTable LoadTicketsByCustomer(int customerId)
        {
            return _ticketRepository.GetTicketsByCustomerId(customerId);
        }

        public void PurchaseTicket(int customerId, string eventType, int quantity, DateTime issueDate)
        {
            decimal price = eventType == "Zoo Visit" ? 20 : 50; 
            string ticketNumber = Guid.NewGuid().ToString();
            decimal totalPrice = price * quantity;

            _ticketRepository.PurchaseTicket(customerId, ticketNumber, issueDate, eventType, totalPrice);
        }
        public void RefundTicket(int ticketId, string refundReason)
        {
            _ticketRepository.RefundTicket(ticketId, refundReason);
        }

    }
}

