using System.Collections.Generic;
using System.Linq;

namespace MunicipalServicesWebApp.Models
{
    public static class UserStore
    {
        // list of users
        public static List<User> Users { get; } = new List<User>();

        // Check if credentials are valid
        public static bool ValidateUser(string username, string password)
        {
            return Users.Any(u => u.Username == username && u.Password == password);
        }

        // Register a new user
        public static bool RegisterUser(string username, string password)
        {
            if (Users.Any(u => u.Username == username))
            {
                return false; 
            }

            Users.Add(new User { Username = username, Password = password });
            return true;
        }
    }
}
