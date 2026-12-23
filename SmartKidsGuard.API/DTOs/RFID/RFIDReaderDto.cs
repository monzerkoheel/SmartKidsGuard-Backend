using SmartKidsGuard.Core.Models;

namespace SmartKidsGuard.API.DTOs.RFID
{
    public class RFIDReaderDto
    {
        public int? Id { get; set; }
        public string? SerialNumber { get; set; }
        public string? ReaderIdentifier { get; set; }
        public RFIDReaderLocationTypes? RFIDReaderLocationType { get; set; }
        public int? SchoolId { get; set; }
    }
}
