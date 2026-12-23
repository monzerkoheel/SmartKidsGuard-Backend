namespace SmartKidsGuard.API.DTOs.Location
{
    public class LocationDto
    {
        public string DeviceIdentifier { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime Timestamp { get; set; }
        public int? BatteryLevel { get; set; }
    }
}
