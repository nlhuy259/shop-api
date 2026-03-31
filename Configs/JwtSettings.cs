namespace Admin_Api.Conifgs
{
    public class JwtSettings
    {
        public string Secret { get; set; } = null!;

        public int AccessTokenExpiration { get; set; }
        public string? Issuer { get; set; } = null;
        public string? Audience { get; set; } = null;
    }
}
