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
    }
}
