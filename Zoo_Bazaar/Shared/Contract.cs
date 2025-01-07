using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class Contract
    {
        public int EmployeeID { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; } 
        public string ContractType { get; set; }
        public decimal Salary { get; set; }
        public string TerminationStatus { get; set; } 
        public string TerminationReason { get; set; }
    }
}
