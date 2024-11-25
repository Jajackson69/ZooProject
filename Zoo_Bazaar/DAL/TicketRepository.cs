using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace DAL
{
    public class TicketRepository : ITicketRepository
    {
        private readonly string _connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_zoo;User Id=dbi526275_zoo;Password=123;";

        public DataTable GetTickets()
        {
            string query = "SELECT * FROM Tickets";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable ticketsTable = new DataTable();
                conn.Open();
                adapter.Fill(ticketsTable);
                return ticketsTable;
            }
        }

        public DataTable GetRefunds()
        {
            string query = "SELECT * FROM Refunds";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable refundsTable = new DataTable();
                conn.Open();
                adapter.Fill(refundsTable);
                return refundsTable;
            }
        }

        public void RefundTicket(int ticketId, string refundReason)
        {
            string query = @"INSERT INTO Refunds (TicketID, RefundDate, RefundsReason, RefundAmount, RefundStatus) 
                     VALUES (@TicketID, @RefundDate, @RefundReason, @RefundAmount, @RefundStatus)";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TicketID", ticketId);
                cmd.Parameters.AddWithValue("@RefundDate", DateTime.Now); // Current date and time
                cmd.Parameters.AddWithValue("@RefundReason", refundReason);
                cmd.Parameters.AddWithValue("@RefundAmount", 0.0m); // Default refund amount, adjust as necessary
                cmd.Parameters.AddWithValue("@RefundStatus", "Pending"); // Default status

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetTicketsByCustomerId(int customerId)
        {
            string query = @"
        SELECT 
            t.TicketID, 
            t.TicketNumber, 
            t.IssueDate, 
            t.Description, 
            t.Price, 
            c.FullName 
        FROM Tickets t
        INNER JOIN Customers c ON t.CustomerID = c.CustomerID
        WHERE t.CustomerID = @CustomerID";

            return ExecuteQuery(query, new SqlParameter("@CustomerID", customerId));
        }

        public void PurchaseTicket(int customerId, string ticketNumber, DateTime issueDate, string description, decimal price)
        {
            string query = @"INSERT INTO Tickets (CustomerID, TicketNumber, IssueDate, Description, Price) 
                     VALUES (@CustomerID, @TicketNumber, @IssueDate, @Description, @Price)";
            ExecuteNonQuery(query,
                new SqlParameter("@CustomerID", customerId),
                new SqlParameter("@TicketNumber", ticketNumber),
                new SqlParameter("@IssueDate", issueDate),
                new SqlParameter("@Description", description),
                new SqlParameter("@Price", price));
        }


        private DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddRange(parameters);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                conn.Open();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }

        private void ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
