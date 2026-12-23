using SmartKidsGuard.Core.Models;

namespace SmartKidsGuard.API.DTOs.SafeZone
{
    public class SafeZoneDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal CenterLatitude { get; set; }
        public decimal CenterLongitude { get; set; }
        public int Radius { get; set; }
        public SafeZoneType Type { get; set; }
        public int ChildId { get; set; }
    }
}
