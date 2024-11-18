namespace Shared
{
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string FullName { get; set; }
        public string Gender { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string HomeAddress { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string BSN { get; set; }
        public string EmergencyContactName { get; set; }
        public string EmergencyContactPhoneNumber { get; set; }
        public string EmergencyContactRelationship { get; set; }
        public int RoleID { get; set; }
        public string ProfileImagePath { get; set; }  

        public Employee(int employeeID, string fullName, string gender, string phoneNumber, string email, string homeAddress,
                        DateTime dateOfBirth, string bsn, string emergencyContactName, string emergencyContactPhoneNumber,
                        string emergencyContactRelationship, int roleID, string ProfileImagePath)  
        {
            EmployeeID = employeeID;
            FullName = fullName;
            Gender = gender;
            PhoneNumber = phoneNumber;
            Email = email;
            HomeAddress = homeAddress;
            DateOfBirth = dateOfBirth;
            BSN = bsn;
            EmergencyContactName = emergencyContactName;
            EmergencyContactPhoneNumber = emergencyContactPhoneNumber;
            EmergencyContactRelationship = emergencyContactRelationship;
            RoleID = roleID;
            ProfileImagePath = ProfileImagePath;
        }
    }
}
