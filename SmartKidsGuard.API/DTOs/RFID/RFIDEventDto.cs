using SmartKidsGuard.Core.Models;

namespace SmartKidsGuard.API.DTOs.RFID
{
    public class RFIDEventDto
    {
        public int Id { get; set; }
        public RFIDEventTypes EventTypes { get; set; }
        public DateTime Timestamp { get; set; }
        public int ReaderId { get; set; }
        public int DeviceId { get; set; }
    }
}
