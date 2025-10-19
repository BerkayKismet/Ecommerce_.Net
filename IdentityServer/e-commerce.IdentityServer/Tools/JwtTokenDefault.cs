namespace ecommerce.IdentityServer.Tools
{
    // ⚠️ GÜVENLİK NOTU ⚠️
    // Bu değerler PLACEHOLDER'dır!
    // User Secrets veya Environment Variables kullanarak override edin
    // Kurulum için README.md'ye bakın
    public class JwtTokenDefault
    {
        public const string ValidAudience = "http://localhost";
        public const string ValidIssuer = "http://localhost";
        public const string Key = "YOUR_JWT_SECRET_KEY_HERE_AT_LEAST_32_CHARACTERS_LONG";
        public const int Expire = 60;
    }
}
