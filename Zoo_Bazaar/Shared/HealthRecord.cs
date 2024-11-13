using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class HealthRecord
    {
        public int RecordID { get; set; }
        public int AnimalID { get; set; }
        public DateTime RecordDate { get; set; }
        public string AnimalName { get; set; }
        public string Species { get; set; }
        public string Details { get; set; }

    }
}
