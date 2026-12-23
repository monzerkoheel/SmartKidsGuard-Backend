using System.ComponentModel.DataAnnotations;

namespace SmartKidsGuard.API.DTOs.Account
{
    public class ForgotPasswordDto
    {
        [Required]
        [RegularExpression(@"^(010|011|012|015)\d{8}$",
         ErrorMessage = "Phone number must be a valid Egyptian mobile number.")]
        public string PhoneNumber { get; set; }
    }
}
