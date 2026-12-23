using System.ComponentModel.DataAnnotations;

namespace SmartKidsGuard.API.DTOs.Parent
{
    public class SetNotificationsDto
    {
        [Required]
        public bool IsEnabled { get; set; }
        public string? DeviceToken { get; set; }
    }
}
