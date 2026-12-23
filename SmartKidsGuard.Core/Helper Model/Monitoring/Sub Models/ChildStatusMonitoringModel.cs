using SmartKidsGuard.Core.Models;


namespace SmartKidsGuard.Core.Helper_Model.Monitoring.Sub_Models
{
    public class ChildStatusMonitoringModel
    {
        public LocationState? LocationState { get; set; }
        public DateTime? LocationStateTime { get; set; }

        public SignalState? SignalState { get; set; }
        public DateTime? SignalStateTime { get; set; }

        public BraceletState? BraceletState { get; set; }
        public DateTime? BraceletStateTime { get; set; }
    }
}
