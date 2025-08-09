using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session_05.Question_02
{
    internal class AuthenticationService: IAuthenticationService
    {
        #region Properties
        public string Username { get; set; }
        public int Password { get; set; }
        public Role UserRole { get; set; }
        #endregion

        #region constractor
        public AuthenticationService(string username, int password)
        {
            Username = username;
            Password = password;
        }
        public AuthenticationService(string username, Role userRole)
        {
            Username = username;
            UserRole = userRole;
        }
        #endregion

        #region Method
        public void AuthenticateUser()
        {
            if ((Username == "afify" && Password == 1234)|((Username == "ail" && Password == 0000)))

                Console.WriteLine("User authenticated successfully.");
            else
                Console.WriteLine("Authentication failed. Invalid username or password.");
        }
        public void AuthorizeUser()
        {
            if ((Username == "afify" && UserRole ==Role.Admin ) | ((Username == "ail" && UserRole == Role.User)))

                Console.WriteLine($"User authorized successfully.   Username: {Username}   UserRole: {UserRole}");
            else
                Console.WriteLine(" User does not have the required role.");


        } 
        #endregion
    }
}
