namespace SmartKidsGuard.API.DTOs.Account
{
    public class RegisterResultDto
    {
        public string PhoneNumber { get; set; }
        public bool IsOtpSent { get; set; } = true;
    }
}
