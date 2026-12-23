using SmartKidsGuard.Core.Models;

namespace SmartKidsGuard.API.DTOs.Child
{
    public class ChildStatusDto
    {
        public int ChildId { get; set; }
        public LocationState? LocationState { get; set; }
        public DateTime? LocationStateTime { get; set; }

        public SignalState? SignalState { get; set; }
        public DateTime? SignalStateTime { get; set; }

        public BraceletState? BraceletState { get; set; }
        public DateTime? BraceletStateTime { get; set; }

        public BatteryState? BatteryState { get; set; }
        public DateTime? BatteryStateTime { get; set; }

        public RFIDState? RFIDState { get; set; }
        public DateTime? RFIDStateTime { get; set; }

        public AIState? AIState { get; set; }
        public DateTime? AIStateTime { get; set; }
    }
}
