namespace SmartKidsGuard.API.DTOs.Account
{
    public class AuthResponseDto
    {
        public string PhoneNumber { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime? Expiration { get; set; }
    }
}
