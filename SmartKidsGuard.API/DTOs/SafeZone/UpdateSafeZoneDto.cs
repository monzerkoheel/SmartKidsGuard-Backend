using System.ComponentModel.DataAnnotations;

namespace SmartKidsGuard.API.DTOs.SafeZone
{
    public class UpdateSafeZoneDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
    }
}
