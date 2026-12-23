using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Models
{
    public class Report : BaseModel
    {
        public DateOnly Date {  get; set; }
        public string Url { get; set; }
        public int ChildId { get; set; }
        public virtual Child Child { get; set; }
    }
}
