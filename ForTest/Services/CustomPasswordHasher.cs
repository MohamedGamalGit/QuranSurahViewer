using System.Security.Cryptography;

namespace ForTest.Services
{
    public class CustomPasswordHasher
    {
        public static string HashPassword(string password)
        {
            // 1. Generate a salt
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // 2. Generate the hash using PBKDF2
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(32); // 256-bit hash

            // 3. Combine salt + hash into one string (base64)
            byte[] hashBytes = new byte[48];
            Array.Copy(salt, 0, hashBytes, 0, 16);      // first 16 bytes = salt
            Array.Copy(hash, 0, hashBytes, 16, 32);     // next 32 bytes = hash

            return Convert.ToBase64String(hashBytes);
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            byte[] hashBytes = Convert.FromBase64String(storedHash);

            // Extract salt
            byte[] salt = new byte[16];
            Array.Copy(hashBytes, 0, salt, 0, 16);

            // Extract actual hash
            byte[] storedHashBytes = new byte[32];
            Array.Copy(hashBytes, 16, storedHashBytes, 0, 32);

            // Hash the input password using same salt
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
            byte[] computedHash = pbkdf2.GetBytes(32);

            // Compare byte by byte
            return storedHashBytes.SequenceEqual(computedHash);
        }
    }
}
