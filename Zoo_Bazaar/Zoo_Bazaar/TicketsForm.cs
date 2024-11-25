using System;
using System.Data;
using System.Windows.Forms;
using BLL;

namespace Zoo_Bazaar
{
    public partial class TicketsForm : Form
    {
        private readonly ITicketService _ticketService;

        public TicketsForm(ITicketService ticketService)
        {
            InitializeComponent();
            _ticketService = ticketService;
            LoadTickets();
            LoadRefunds();
            dataGridViewTickets.SelectionChanged += dataGridViewTickets_SellectionChanged;
        }

        private void LoadTickets()
        {
            try
            {
                DataTable tickets = _ticketService.LoadTickets();
                if (tickets != null && tickets.Rows.Count > 0)
                {
                    dataGridViewTickets.DataSource = tickets;
                }
                else
                {
                    MessageBox.Show("No tickets found.");
                    dataGridViewTickets.DataSource = CreateEmptyTicketsTable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading tickets: {ex.Message}");
                dataGridViewTickets.DataSource = CreateEmptyTicketsTable();
            }
        }

        private void LoadRefunds()
        {
            try
            {
                DataTable refunds = _ticketService.LoadRefunds();
                if (refunds != null && refunds.Rows.Count > 0)
                {
                    dataGridViewRefunds.DataSource = refunds;
                }
                else
                {
                    MessageBox.Show("No refunds found.");
                    dataGridViewRefunds.DataSource = CreateEmptyRefundsTable();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading refunds: {ex.Message}");
                dataGridViewRefunds.DataSource = CreateEmptyRefundsTable();
            }
        }

        private DataTable CreateEmptyTicketsTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("TicketID", typeof(int));
            table.Columns.Add("EmployeeID", typeof(int));
            table.Columns.Add("TicketNumber", typeof(string));
            table.Columns.Add("IssueDate", typeof(DateTime));
            table.Columns.Add("Description", typeof(string));
            table.Columns.Add("ResolutionDate", typeof(DateTime));
            return table;
        }

        private DataTable CreateEmptyRefundsTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("RefundID", typeof(int));
            table.Columns.Add("TicketID", typeof(int));
            table.Columns.Add("RefundRequestDate", typeof(DateTime));
            table.Columns.Add("RefundReason", typeof(string));
            table.Columns.Add("RefundAmount", typeof(decimal));
            table.Columns.Add("RefundStatus", typeof(string));
            table.Columns.Add("RefundDate", typeof(DateTime));
            return table;
        }

        private void label4_Click(object sender, EventArgs e)
        {
            // Placeholder for label click event
        }

        private void buttonRefundsTickets_Click(object sender, EventArgs e)
        {
            if (dataGridViewTickets.CurrentRow == null || dataGridViewTickets.CurrentRow.Cells["TicketID"] == null)
            {
                MessageBox.Show("Please select a ticket to refund.");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxRefundReason.Text))
            {
                MessageBox.Show("Please provide a reason for the refund.");
                return;
            }

            int ticketId = Convert.ToInt32(dataGridViewTickets.CurrentRow.Cells["TicketID"].Value);
            string refundReason = textBoxRefundReason.Text;

            try
            {
                _ticketService.RefundTicket(ticketId, refundReason);
                MessageBox.Show("Refund request submitted successfully!");

                // Reload refunds to reflect the new refund
                LoadRefunds();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing refund: {ex.Message}");
            }
        }

        private void ButtonClear_Click(object sender, EventArgs e)
        {
            textBoxEmployeeID.Clear();
        }

        private void dataGridViewTickets_SellectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewTickets.CurrentRow != null && dataGridViewTickets.CurrentRow.Cells["TicketID"] != null)
            {
                // Fetch the TicketID from the selected row
                object ticketIdValue = dataGridViewTickets.CurrentRow.Cells["TicketID"].Value;

                if (ticketIdValue != DBNull.Value)
                {
                    // Update the TicketIDTextbox
                    textBoxEmployeeID.Text = ticketIdValue.ToString();
                }
                else
                {
                    // Clear the textbox if no valid TicketID is selected
                    textBoxEmployeeID.Clear();
                }
            }
        }
    }
}
