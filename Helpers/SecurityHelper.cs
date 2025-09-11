using System.Security.Cryptography;
using System.Text;

namespace AdProHelpDesk.Helpers
{
    public static class SecurityHelper
    {
        public static string HashSenha(string senha)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(senha);
            var hash = sha256.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }
    }
}
