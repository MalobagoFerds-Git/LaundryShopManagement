using System.Security.Cryptography;
using System.Text;
using LaundryDataLogic;

namespace LaundryBusinessLogic
{
    public class AuthenticationService
    {
        private readonly IUserRepository _repo;

        public AuthenticationService() : this(new SqlUserRepository()) { }

        public AuthenticationService(IUserRepository repo)
        {
            _repo = repo;
        }

        public bool LoginAdmin(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password)) return false;

            string? stored = _repo.GetPasswordHash(username.Trim());
            return stored != null && string.Equals(stored, Hash(password), StringComparison.OrdinalIgnoreCase);
        }

        private static string Hash(string text) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }
}
