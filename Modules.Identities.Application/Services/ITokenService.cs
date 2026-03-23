using Modules.Identities.Domain.Entities;

namespace Modules.Identities.Application.Services
{
    public interface ITokenService
    {
        Task<string> GenerateAccessToken(UserEntity user);
    }
}
