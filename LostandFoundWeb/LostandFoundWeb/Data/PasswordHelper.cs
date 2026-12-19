using System.Security.Cryptography;
using System.Text;

namespace LostandFoundWeb.Data
{
    public static class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            byte[] bytes = Encoding.Unicode.GetBytes(password);
            byte[] hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash);
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
                return false;

            string computedHash = HashPassword(password);

            return CryptographicOperations.FixedTimeEquals(
                Encoding.ASCII.GetBytes(computedHash),
                Encoding.ASCII.GetBytes(storedHash.Trim().ToUpperInvariant())
            );
        }
    }
}