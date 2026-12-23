using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Models
{
    public class School : BaseModel
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Code { get; set; }
        public string SupportEmail { get; set; }
        public string SchoolAdministrationPhoneNumber { get; set; }
        public string SupervisorBusPhoneNumber { get; set; }
        public string SchoolSecurityPhoneNumber { get; set; }
        public virtual ICollection<Child> Students { get; set; } = new HashSet<Child>();
        public virtual ICollection<RFIDReader> RFIDReaders { get; set; } = new HashSet<RFIDReader>();
        public virtual ICollection<Device> Devices { get; set; } = new HashSet<Device>();

    }
}
