using System.ComponentModel.DataAnnotations;

namespace SmartKidsGuard.API.DTOs.School
{
    public class CreateSchoolDto
    {
        [Required]
        public string Name { get; set; }
        public string Address { get; set; }
        [Required]
        public string Code { get; set; }

        [EmailAddress]
        public string SupportEmail { get; set; }
        [Required]
        [RegularExpression(@"^(010|011|012|015)\d{8}$",
        ErrorMessage = "Phone number must be a valid Egyptian mobile number.")]
        public string SchoolAdministrationPhoneNumber { get; set; }
        [Required]
        [RegularExpression(@"^(010|011|012|015)\d{8}$",
        ErrorMessage = "Phone number must be a valid Egyptian mobile number.")]
        public string SupervisorBusPhoneNumber { get; set; }
        [Required]
        [RegularExpression(@"^(010|011|012|015)\d{8}$",
        ErrorMessage = "Phone number must be a valid Egyptian mobile number.")]
        public string SchoolSecurityPhoneNumber { get; set; }
    }
}
