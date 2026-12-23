using SmartKidsGuard.Core.Helper_Model.Monitoring.Sub_Models;
using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Helper_Model.Monitoring
{
    public class LastChildLocationMonitoringModel
    {
        public string FullName { get; set; }
        public int ChildId { get; set; }
        public string SchoolName { get; set; }
        public int DeviceId { get; set; }
        public DeviceState? ChildDeviceState { get; set; }
        public ChildStatusMonitoringModel? ChildStatus { get; set; }
        public DeviceLocationMonitoringModel? LastLocation { get; set; }
        public NotificationMonitoringModel? LastNotification { get; set; }
    }
}
