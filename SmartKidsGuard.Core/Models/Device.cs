using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Models
{
    public enum DeviceState
    {
        PendingActivation,
        Active,
        Broken,
        Deactivated,
        Lost
    }
    public class Device : BaseModel
    {
        public string SerialNumber { get; set; }
        public string DeviceIdentifier { get; set; }
        public DeviceState Status { get; set; } = DeviceState.PendingActivation;
        public DateOnly? ManufactureDate {  get; set; }
        public DateOnly? DeactivateDate { get; set; }
        public string SecurityKey { get; set; }
        public int? ChildId { get; set; }
        public virtual Child? Child { get; set; }
        public int? SchoolId { get; set; }
        public virtual School? School { get; set; }
        public virtual ICollection<DeviceLocation> DeviceLocations { get; set; } = new HashSet<DeviceLocation>();
    }
}
