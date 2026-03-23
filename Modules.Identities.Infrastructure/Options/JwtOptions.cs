namespace Modules.Identities.Infrastructure.Options
{
    public sealed class JwtOptions
    {
        public const string Name = "JwtOptions";
        public int ExpiredHours { get; set; }
        public string SecretKey { get; set; }
        public string Issuer { get; set; }
        public string[] Audience { get; set; }
    }
}
