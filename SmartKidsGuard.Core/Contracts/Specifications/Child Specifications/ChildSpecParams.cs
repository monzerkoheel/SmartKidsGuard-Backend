using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.Specifications.Child_Specifications
{
    public class ChildSpecParams
    {
        public string? Search { get; set; }
        public int? SchoolId { get; set; }

        private int pageSize = 10;
        public int PageSize
        {
            get => pageSize;
            set => pageSize = value > 50 ? 50 : value;
        }

        public int PageIndex { get; set; } = 1;
    }
}
