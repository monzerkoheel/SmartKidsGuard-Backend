namespace SmartKidsGuard.API.DTOs.Device
{
    public class SchoolDevicesFileDto
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public DateTime CreatedAt { get; set; }
        public string FilePath { get; set; }
        public string? School { get; set; }
    }
}
