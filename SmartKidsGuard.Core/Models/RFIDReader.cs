using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Xml;

namespace SmartKidsGuard.Core.Models
{
    public enum RFIDReaderLocationTypes
    {
        Bus,
        Gate
    }
    public class RFIDReader : BaseModel
    {
        public string SerialNumber { get; set; }
        public string ReaderIdentifier { get; set; }
        public RFIDReaderLocationTypes? RFIDReaderLocationType { get; set; }
        public int? SchoolId { get; set; }
        public virtual School? School { get; set; }
        public virtual ICollection<RFIDEvent> RFIDEvents { get; set; } = new HashSet<RFIDEvent>();

    }
}
