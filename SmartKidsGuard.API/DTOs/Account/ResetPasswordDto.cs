using System.ComponentModel.DataAnnotations;

namespace SmartKidsGuard.API.DTOs.Account
{
    public class ResetPasswordDto
    {
        [Required]
        [RegularExpression(@"^(010|011|012|015)\d{8}$",
         ErrorMessage = "Phone number must be a valid Egyptian mobile number.")]
        public string PhoneNumber { get; set; }

        [Required]
        public string ResetSessionToken { get; set; }

        [Required]
        [RegularExpression(@"^(?=.{8,20}$)(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]+$",
        ErrorMessage = "Password must be 8–20 characters long and include at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string NewPassword { get; set; }

        [Required]
        public string NewPasswordConfirm { get; set; }
    }
}
