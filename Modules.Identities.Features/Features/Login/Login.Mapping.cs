namespace Modules.Identities.Features.Features.Login
{
    public static class LoginMappingExtensions
    {
        public static LoginCommand MapToCommand(this LoginRequest request)
            => new(request.Email, request.Password);
    }
}
