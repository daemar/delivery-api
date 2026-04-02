using Delivery.Application.Interface.Services;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Application.Services
{
    public class HashingService : IHashingService
    {
        public const int SALT_BYTE_SIZE = 24;
        public const int HASH_BYTE_SIZE = 24;
        public const int PBKDF2_ITERATIONS = 1000;

        public string CreateHash(string password, out string salt)
        {
            byte[] tmpSalt = new byte[SALT_BYTE_SIZE];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(tmpSalt);
            }

            salt = Convert.ToBase64String(tmpSalt);

            byte[] hash = PBKDF2(password, tmpSalt, PBKDF2_ITERATIONS, HASH_BYTE_SIZE);
            return Convert.ToBase64String(hash);
        }

        public bool ValidatePassword(string password, string correctHash, string salt)
        {
            byte[] tmpSalt = Convert.FromBase64String(salt);
            byte[] hash = Convert.FromBase64String(correctHash);

            byte[] testHash = PBKDF2(password, tmpSalt, PBKDF2_ITERATIONS, HASH_BYTE_SIZE);
            var result = SlowEquals(hash, testHash);
            return SlowEquals(hash, testHash);
        }

        private bool SlowEquals(byte[] a, byte[] b)
        {
            uint diff = (uint)a.Length ^ (uint)b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
            {
                diff |= (uint)(a[i] ^ b[i]);
            }
            return diff == 0;
        }

        private byte[] PBKDF2(string password, byte[] salt, int iterations, int outputBytes)
        {
            return KeyDerivation.Pbkdf2(password, salt, KeyDerivationPrf.HMACSHA256, iterations, outputBytes);
        }
    }
}
