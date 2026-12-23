using SmartKidsGuard.Core.Models;
using System.ComponentModel.DataAnnotations;

namespace SmartKidsGuard.API.DTOs.SafeZone
{
    public class CreateSafeZoneDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public decimal CenterLatitude { get; set; }

        [Required]
        public decimal CenterLongitude { get; set; }

        [Required]
        public SafeZoneType Type { get; set; }
        [Required]
        public int ChildId { get; set; }
    }
}
