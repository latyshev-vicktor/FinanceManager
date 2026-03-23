namespace Modules.Identities.Features.Features.RegisterUser
{
    public static class RegisterUserMappingExtension
    {
        public static RegisterUserCommand MapToCommand(this RegisterUserRequest request)
        {
            return new RegisterUserCommand(
                request.UserName,
                request.Email,
                request.Password,
                request.FirstName,
                request.LastName,
                request.BirthDay);
        }
    }
}
