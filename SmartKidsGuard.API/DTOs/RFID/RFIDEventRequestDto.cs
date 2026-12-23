using SmartKidsGuard.Core.Models;
using System.ComponentModel.DataAnnotations;

namespace SmartKidsGuard.API.DTOs.RFID
{
    public class RFIDEventRequestDto
    {
        [Required]
        public string DeviceIdentifier { get; set; }
        [Required]
        public string ReaderIdentifier { get; set; }
        [Required]
        public RFIDEventTypes EventTypes { get; set; }
    }
}
