using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Helper_Model.Monitoring.Sub_Models
{
    public class NotificationMonitoringModel
    {
        public string Title { get; set; }
        public string Details { get; set; }
        public NotificationType Type { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsSend { get; set; }
        public int EventId { get; set; }
    }
}
