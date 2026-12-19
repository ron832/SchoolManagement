
using System;
using System.Security.Cryptography;

namespace SchoolManagementSystem.Helpers
{
    public static class PasswordHasher
    {
        private const int Iterations = 210000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static void CreateHash(
            string password,
            out string hash,
            out string salt)
        {
            byte[] saltBytes = new byte[SaltSize];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                saltBytes,
                Iterations,
                HashAlgorithmName.SHA256))
            {
                byte[] hashBytes = pbkdf2.GetBytes(HashSize);

                hash = Convert.ToBase64String(hashBytes);
                salt = Convert.ToBase64String(saltBytes);
            }
        }

        public static bool Verify(
            string password,
            string storedHash,
            string storedSalt)
        {
            try
            {
                byte[] saltBytes =
                    Convert.FromBase64String(storedSalt);

                byte[] expectedHash =
                    Convert.FromBase64String(storedHash);

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    password,
                    saltBytes,
                    Iterations,
                    HashAlgorithmName.SHA256))
                {
                    byte[] actualHash =
                        pbkdf2.GetBytes(HashSize);

                    return FixedTimeEquals(
                        actualHash,
                        expectedHash);
                }
            }
            catch
            {
                return false;
            }
        }

        private static bool FixedTimeEquals(
            byte[] a,
            byte[] b)
        {
            if (a == null || b == null ||
                a.Length != b.Length)
                return false;

            int result = 0;

            for (int i = 0; i < a.Length; i++)
            {
                result |= a[i] ^ b[i];
            }

            return result == 0;
        }
    }
}
