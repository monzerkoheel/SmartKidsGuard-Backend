using System.ComponentModel.DataAnnotations;

namespace SmartKidsGuard.API.DTOs.Account
{
    public class RegisterDto
    {
        [Required]
        public string FullName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [RegularExpression(@"^(010|011|012|015)\d{8}$",
        ErrorMessage = "Phone number must be a valid Egyptian mobile number.")]
        public string PhoneNumber { get; set; }

        [Required]
        [RegularExpression(@"^(?=.{8,20}$)(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]+$",
        ErrorMessage = "Password must be 8–20 characters long and include at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string Password { get; set; }

        [Required]
        public string ConfirmPassword { get; set; }
    }
}
