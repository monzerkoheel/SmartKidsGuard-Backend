using System.ComponentModel.DataAnnotations;

namespace SmartKidsGuard.API.DTOs.Account
{
    public class VerifyOtpResultDto
    {
        public string PhoneNumber { get; set; }

        public string Token { get; set; }
    }
}
