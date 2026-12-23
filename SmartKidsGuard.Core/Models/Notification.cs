using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Models
{
    public enum NotificationType
    {
        Info,
        Warning,
        Critical
    }
    public class Notification : BaseModel
    {
        public string Title { get; set; }
        public string Details { get; set; }
        public NotificationType Type { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsSend { get; set; } = false;
        public int ChildId { get; set; }
        public int EventId { get; set; }
        public int RetryCount { get; set; } = 0;
        public virtual ChildEvent Event { get; set; }
        public virtual Child Child { get; set; }
    }
}
