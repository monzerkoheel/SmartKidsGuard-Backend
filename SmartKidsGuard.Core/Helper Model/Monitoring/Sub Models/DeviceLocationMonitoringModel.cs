using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Helper_Model.Monitoring.Sub_Models
{
    public class DeviceLocationMonitoringModel
    {
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime Timestamp { get; set; }
        public int? BatteryLevel { get; set; }
        public bool IsProcessed { get; set; }
    }
}
