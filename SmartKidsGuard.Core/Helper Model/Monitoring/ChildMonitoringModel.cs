using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Helper_Model.Monitoring
{
    public class ChildMonitoringModel
    {
        public int ChildId { get; set; }
        public string FullName { get; set; }
        public bool IsInSafeZone { get; set; }
        public bool IsSignalLost { get; set; }
        public int? BatteryLevel { get; set; }
    }
}
