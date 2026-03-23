using Modules.Identities.Application.Services;

namespace Modules.Identities.Infrastructure.Implementation.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        public string HashPassword(string password)
            => BCrypt.Net.BCrypt.EnhancedHashPassword(password);

        public bool VerifyHashedPassword(string password, string hashedPassword)
            => BCrypt.Net.BCrypt.EnhancedVerify(password, hashedPassword);
    }
}
