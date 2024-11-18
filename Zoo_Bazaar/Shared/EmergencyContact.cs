using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class EmergencyContact
    {
        public string PhoneNumber { get; set; }
        public string FullName { get; set; }
        public string Relationship { get; set; }

        // Constructor
        public EmergencyContact(string phoneNumber, string fullName, string relationship)
        {
            PhoneNumber = phoneNumber;
            FullName = fullName;
            Relationship = relationship;
        }
    }
}
