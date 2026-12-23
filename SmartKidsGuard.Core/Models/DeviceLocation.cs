using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Models
{
    public class DeviceLocation : BaseModel
    {
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime Timestamp { get; set; }
        public int? BatteryLevel { get; set; }
        public bool IsProcessed { get; set; } = false;
        public int DeviceId { get; set; }
        public virtual Device Device { get; set; }
    }
}
