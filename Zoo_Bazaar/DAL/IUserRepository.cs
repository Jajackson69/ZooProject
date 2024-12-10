using Shared;

namespace DAL
{
    public interface IUserRepository
    {
        // Method to validate user info (email and password)
        LoginStatus CheckNonUserCredentials(string email, string password, out int roleId);

        // Method to check if the user is authorized to log in on the desktop app
        LoginStatus CheckDesktopLogin(string email, string password);

        // Method to check if the user is authorized to log in on the web app (role 4 for users)
        LoginStatus CheckWebLogin(string email, string password);

        // Method to register a new user
        bool RegisterUser(string email, string password, string firstName, string lastName, int roleId);
        public int GetEmployeeIdByEmail(string email);
        public int GetCustomerIdByEmail(string email);
        void GetCustomerByEmail(string email, out int customerId, out string fullName, out string emailAddress, out string password, out int roleId, out DateTime dateCreated);
        void UpdateProfilePicture(string username, string profilePicturePath);


    }
}
