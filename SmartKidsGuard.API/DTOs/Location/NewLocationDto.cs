using System.ComponentModel.DataAnnotations;

namespace SmartKidsGuard.API.DTOs.Location
{
    public class NewLocationDto
    {
        [Required]
        public string DeviceIdentifier { get; set; }
        [Required]
        public decimal Latitude { get; set; }
        [Required]
        public decimal Longitude { get; set; }
        public int? BatteryLevel { get; set; }
    }
}
