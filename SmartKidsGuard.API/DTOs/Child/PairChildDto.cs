using System.ComponentModel.DataAnnotations;

namespace SmartKidsGuard.API.DTOs.Child
{
    public class PairChildDto
    {
        [Required]
        public string studentId {  get; set; }
        [Required]
        public string securityKey { get; set; }
    }
}
