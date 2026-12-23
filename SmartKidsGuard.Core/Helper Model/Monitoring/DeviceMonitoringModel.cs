using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Helper_Model.Monitoring
{
    public class DeviceMonitoringModel
    {
        public string DeviceIdentifier { get; set; }
        public string Status { get; set; }
        public int? BatteryLevel { get; set; }
    }
}
