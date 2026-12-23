using SmartKidsGuard.Core.Models;

namespace SmartKidsGuard.API.DTOs
{
    public class NotificationDto
    {
        public string Title { get; set; }
        public string Details { get; set; }
        public NotificationType Type { get; set; }
        public DateTime DateTime { get; set; }
    }
}
