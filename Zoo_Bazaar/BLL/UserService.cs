using Shared;
using DAL;

namespace BLL
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public LoginStatus CheckDesktopLogin(string email, string password)
        {
            return _userRepository.CheckDesktopLogin(email, password);
        }

        public LoginStatus CheckWebLogin(string email, string password)
        {
            return _userRepository.CheckWebLogin(email, password);
        }

        public bool RegisterUser(string email, string password, string firstName, string lastName, int roleId)
        {
            return _userRepository.RegisterUser(email, password, firstName, lastName, roleId);
        }

        public LoginStatus Login(string email, string password)
        {
            var status = _userRepository.CheckWebLogin(email, password);

            // Handle the login result from the repository method
            switch (status)
            {
                case LoginStatus.Success:
                    return LoginStatus.Success;

                case LoginStatus.UserNotFound:
                    return LoginStatus.UserNotFound;

                case LoginStatus.InvalidPassword:
                    return LoginStatus.InvalidPassword;

                case LoginStatus.NotUser:
                    return LoginStatus.NotUser;

                case LoginStatus.DatabaseError:
                    return LoginStatus.DatabaseError;

                default:
                    return LoginStatus.DatabaseError;
            }
        }
        public int GetEmployeeIdByEmail(string email)
        {
            return _userRepository.GetEmployeeIdByEmail(email);
        }
        public int GetCustomerIdByEmail(string email)
        { return _userRepository.GetCustomerIdByEmail(email); }
       
        public void GetCustomerByEmail(string email, out int customerId, out string fullName, out string emailAddress, out string password, out int roleId, out DateTime dateCreated)
        {
            // Call the UserRepository method to get customer data
            _userRepository.GetCustomerByEmail(email, out customerId, out fullName, out emailAddress, out password, out roleId, out dateCreated);
        }
        public void GetEmployeeByEmail(string email, out int employeeId, out string fullName, out string emailAddress, out string password, out int roleId, out DateTime dateCreated)
        { _userRepository.GetEmployeeByEmail(email, out employeeId, out fullName, out emailAddress, out password, out roleId, out dateCreated); }
        public void UpdateCustomerEmail(int customerId, string email)
        { _userRepository.UpdateCustomerEmail(customerId, email); }
        public void UpdateCustomerPassword(int customerId, string password)
        { _userRepository.UpdateCustomerPassword(customerId, password); }
        public void AddActivityLog(int customerId, string activityType, string oldValue, string newValue)
        { _userRepository.AddActivityLog(customerId, activityType, oldValue, newValue); }
        public void UpdateProfilePicture(int customerId, string profilePicturePath)
        { _userRepository.UpdateProfilePicture(customerId, profilePicturePath); }
        public string GetRoleNameById(int roleId)
        {
            return _userRepository.GetRoleNameById(roleId);
        }
        public void GetUserByEmail(string email, out int userId, out string fullName, out string emailAddress, out string password, out int roleId, out DateTime dateCreated)
        { _userRepository.GetUserByEmail(email, out userId, out fullName, out emailAddress, out password, out roleId, out dateCreated ); }
        public int GetUserIdByEmail(string email)
        { return _userRepository.GetUserIdByEmail(email); }
        public int GetRoleIdByEmail(string email)
        { return _userRepository.GetRoleIdByEmail(email); }
        public void UpdateEmployeePassword(int employeeId, string password)
        { _userRepository.UpdateEmployeePassword(employeeId, password); }
        public void UpdateEmployeeEmail(int employeeId, string email)
        { _userRepository.UpdateEmployeeEmail(employeeId, email); }
    }
}
