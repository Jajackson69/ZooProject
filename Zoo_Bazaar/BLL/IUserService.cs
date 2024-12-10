using Shared;

namespace BLL
{
    public interface IUserService
    {
        // Method to handle login functionality for users (role 4)
        LoginStatus Login(string email, string password);

        // Method to check if the user is authorized to log in on the desktop application
        LoginStatus CheckDesktopLogin(string email, string password);

        // Method to register a new user
        bool RegisterUser(string email, string password, string firstName, string lastName, int roleId);

        // Method to check if the user is authorized to log in on the web application (role 4)
        LoginStatus CheckWebLogin(string email, string password);
        int GetEmployeeIdByEmail(string email);
        int GetCustomerIdByEmail(string email);
        void UpdateProfilePicture(string username, string profilePicturePath);
        void GetCustomerByEmail(string email, out int customerId, out string fullName, out string emailAddress, out string password, out int roleId, out DateTime dateCreated);

    }
}
