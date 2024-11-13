using System;
using System.Windows.Forms;
using BLL;  
using Shared;  // Reference to Shared for LoginStatus
using DAL; 

namespace Zoo_Bazaar
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            
            IUserRepository userRepository = new UserRepository();

            // Instantiate the UserService (BLL) and inject UserRepository
            IUserService userService = new UserService(userRepository);

            // Pass the UserService instance to the LoginForm constructor
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm(userService));  // Pass the BLL service to the form
        }
    }
}
