using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Models
{
    public enum RFIDEventTypes
    {
        CheckIn,
        CheckOut
    }
    public class RFIDEvent : BaseModel
    {
        public RFIDEventTypes EventTypes {  get; set; }
        public DateTime Timestamp { get; set; }
        public int ReaderId { get; set; }
        public virtual RFIDReader RFIDReader { get; set; }
        public int DeviceId { get; set; }
        public virtual Device Device { get; set; }


    }
}
