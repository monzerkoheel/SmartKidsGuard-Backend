using SmartKidsGuard.Core.Models;

namespace SmartKidsGuard.API.DTOs.Device
{
    public class DeviceDto
    {
        public int Id { get; set; }

        public string SerialNumber { get; set; }

        public string DeviceIdentifier { get; set; }

        public DeviceState Status { get; set; }

        public DateOnly? ManufactureDate { get; set; }

        public DateOnly? DeactivateDate { get; set; }

        public int? ChildId { get; set; }

        public int? SchoolId { get; set; }
    }
}
