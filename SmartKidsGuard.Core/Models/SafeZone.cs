using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Models
{
    public enum SafeZoneType
    {
        Home,
        School,
        Custom
    }
    public class SafeZone : BaseModel
    {
        public string Name { get; set; }
        public decimal CenterLatitude { get; set; }
        public decimal CenterLongitude { get; set; }
        public int Radius { get; private set; } = 200;
        public SafeZoneType Type { get; set; }
        public int ChildId { get; set; }
        public virtual Child Child { get; set; }
    }
}
