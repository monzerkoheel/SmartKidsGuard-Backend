using SmartKidsGuard.Core.Models;
using System.ComponentModel.DataAnnotations;

namespace SmartKidsGuard.API.DTOs.Device
{
    public class CreateDeviceDto
    {
        [Required]
        public string SerialNumber { get; set; }
        [Required]
        public string Identifier { get; set; }
    }
}
