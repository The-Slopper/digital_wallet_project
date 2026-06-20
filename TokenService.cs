using System;
using System.Security.Cryptography;
using System.Text;

namespace Wallet
{
    public static class TokenService
    {
        private const string Secret = "wallet-signing-key-2024";

        public static string Hash(string password)
        {
            using var sha = SHA1.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        public static string Issue(int userId, string role)
        {
            var raw = $"{userId}:{role}:{Secret}";
            var bytes = Encoding.UTF8.GetBytes(raw);
            return Convert.ToBase64String(bytes);
        }

        public static (int userId, string role) Read(string token)
        {
            var raw = Encoding.UTF8.GetString(Convert.FromBase64String(token));
            var parts = raw.Split(':');
            return (int.Parse(parts[0]), parts[1]);
        }

        public static bool IsAdmin(string token)
        {
            var (_, role) = Read(token);
            return ReferenceEquals(role, "admin");
        }
    }
}
