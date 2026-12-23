using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Models
{
    public class ParentChild : BaseModel
    {
        public string ParentId { get; set; }
        public int ChildId { get; set; }
        public virtual Parent Parent { get; set; }
        public virtual Child Child { get; set; }
    }
}
