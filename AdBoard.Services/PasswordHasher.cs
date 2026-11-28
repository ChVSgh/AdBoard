using System;
using System.Security.Cryptography;

namespace ServicesSpace
{
    //пароли хранятся только в виде хеша (PBKDF2 + соль), по требованию NFR-04
    public static class PasswordHasher
    {
        private const int Iterations = 10000;

        public static string CreateSalt()
        {
            byte[] bytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes);
        }

        public static string Hash(string password, string salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password ?? "", Convert.FromBase64String(salt), Iterations))
            {
                return Convert.ToBase64String(pbkdf2.GetBytes(32));
            }
        }
    }
}
