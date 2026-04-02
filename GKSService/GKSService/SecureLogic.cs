
using Alias = BCrypt.Net;
namespace GKSBusiness
{
    public class Secure
    {
        public static string GetRandomSalt()
        {
            return Alias.BCrypt.GenerateSalt(12);
        }

        public static string HashPassword(string password, string HashSalt)
        {
            return Alias.BCrypt.HashPassword(password, HashSalt);
        }

        public static bool ValidatePassword(string password, string HashSalt, string HashValue)
        {
            return Alias.BCrypt.Verify(HashPassword(password, HashSalt), HashValue);
        }
    }
}
