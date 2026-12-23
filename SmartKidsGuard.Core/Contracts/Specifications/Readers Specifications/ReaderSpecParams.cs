using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.Specifications.Readers_Specifications
{
    public class ReaderSpecParams
    {
        public string? SerialNumber { get; set; }
        public string? ReaderIdentifier { get; set; }
        public RFIDReaderLocationTypes? Type { get; set; }
        public int? SchoolId { get; set; }
    }
}
