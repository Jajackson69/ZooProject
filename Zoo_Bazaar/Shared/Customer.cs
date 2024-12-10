namespace Shared
{
    public class Customer
    {
        public int CustomerId { get; set; } // Maps to the CustomerID column in the database
        public string Email { get; set; } // Maps to the Email column
        public string Password { get; set; } // Maps to the Password column
        public string FullName { get; set; } // Maps to FullName column
        public int RoleId { get; set; } // Maps to RoleID column
        public string ProfilePicture { get; set; } // Maps to ProfilePicture column
    }
}
