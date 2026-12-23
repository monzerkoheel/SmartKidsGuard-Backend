namespace SmartKidsGuard.Core.Models
{
    public enum LocationState
    {
        Unknown,
        UnknownFromTowHours,
        UnknownFromSixHours,
        InsideSafeZone,
        OutsideSafeZone
    }

    public enum SignalState
    {
        Normal,
        Lost
    }

    public enum BraceletState
    {
        Worn,
        Removed
    }

    public enum BatteryState
    {
        Normal,
        Critical
    }

    public enum RFIDState
    {
        None,
        InBus,
        InSchool
    }

    public enum AIState
    {
        Advice,
        Warning,
    }
    public class ChildStatus : BaseModel
    {
        public int ChildId { get; set; }
        public Child Child { get; set; }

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
