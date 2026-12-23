using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Models
{
    public enum EventType
    {
        EnterZone,
        ExitZone,
        UnknownLocation,
        StayedInUnknownLocation,
        ExtendedStayInUnknownLocation,
        SignalLost,
        SignalRestored,
        AIAdvice,
        AIWarning,
        BatteryLow,
        BraceletRemoved,
        BraceletWorn,
        EnteredBus,
        ExitedBus,
        EnteredSchool,
        ExitedSchool
    }
    public class ChildEvent : BaseModel
    {
        public EventType EventType { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int ChildId { get; set; }
        public int? SafeZoneId { get; set; }
        public string? Message { get; set; }
        public bool IsProcessed { get; set; } = false;
        public Child? Child { get; set; }
        public SafeZone? SafeZone { get; set; }
    }
}
