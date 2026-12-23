using System.ComponentModel.DataAnnotations;

namespace SmartKidsGuard.API.DTOs.Account
{
    public class RefreshTokenDto
    {
        [Required]
        public string Token { get; set; }
    }
}
