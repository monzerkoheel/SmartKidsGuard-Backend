using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.Specifications.Device_Specifications
{
    public class DeviceSpecParams
    {
        private const int MaxPageSize = 50;
        public int PageIndex { get; set; } = 1;
        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
        }
        public string? SerialNumber { get; set; }
        public string? DeviceIdentifier { get; set; }
        public DeviceState? Status { get; set; }
        public DateOnly? ManufactureDateFrom { get; set; }
        public DateOnly? ManufactureDateTo { get; set; }
        public int? SchoolId { get; set; }
        public int? ChildId { get; set; }
        public string? Sort { get; set; }
    }
}
