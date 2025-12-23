namespace JwtAuthSample.ViewModel
{
    public class TokenViewModel
    {
        public string? Name { get; set; }
        public DateTime LoginTime { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
    }
}
