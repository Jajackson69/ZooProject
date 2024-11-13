using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class AnimalCaretaker
    {
        public int AnimalID { get; set; }
        public int CaretakerID { get; set; }
        public DateTime AssignedDate { get; set; }
        public string CaretakerName { get; set; }
        public string CaretakerEmail { get; set; }
        // Foreign key to the Employee (Caretaker)
        public Employee Caretaker { get; set; }
    }

}
