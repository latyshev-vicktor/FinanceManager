using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Modules.Identities.Application.Services;
using Modules.Identities.Domain.Entities;
using Modules.Identities.Infrastructure.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static Modules.Identities.Infrastructure.Constants;

namespace Modules.Identities.Infrastructure.Implementation.Services
{
    public class TokenService(IOptions<JwtOptions> jwtOptions) : ITokenService
    {
        private readonly JwtOptions _options = jwtOptions.Value;

        public Task<string> GenerateAccessToken(UserEntity user)
        {
            var signInCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey)), SecurityAlgorithms.HmacSha256);

            var roles = user.Roles;
            var permissions = roles.SelectMany(x => x.Permissions);

            var clamis = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName),
                new(ClaimTypes.Email, user.Email.Value),
                new(CustomClaimName.FirstName, user.FullName.FirstName),
                new(CustomClaimName.LastName, user.FullName.LastName)
            };

            var roleClaims = roles.Select(x =>
            {
                return new Claim(ClaimTypes.Role, x.Name);
            });

            var permissionsClaims = permissions.Select(x =>
            {
                return new Claim(CustomClaimName.Permission, x.Name);
            });

            var audienceClaims = _options.Audience.Select(x =>
            {
                return new Claim(JwtRegisteredClaimNames.Aud, x);
            });

            clamis.AddRange(roleClaims);
            clamis.AddRange(permissionsClaims);
            clamis.AddRange(audienceClaims);

            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                claims: clamis,
                signingCredentials: signInCredentials,
                expires: DateTime.UtcNow.AddHours(_options.ExpiredHours));

            return Task.FromResult(new JwtSecurityTokenHandler().WriteToken(token));
        }
    }
}
