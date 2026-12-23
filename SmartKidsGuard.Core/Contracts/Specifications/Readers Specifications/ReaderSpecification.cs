using SmartKidsGuard.Core.Contracts.Specifications.Device_Specifications;
using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.Specifications.Readers_Specifications
{
    public class ReaderSpecification : BaseSpecification<RFIDReader>
    {
        public ReaderSpecification(ReaderSpecParams specParams)
            : base(r =>
                (string.IsNullOrEmpty(specParams.SerialNumber) || r.SerialNumber == specParams.SerialNumber) &&
                (string.IsNullOrEmpty(specParams.ReaderIdentifier) || r.ReaderIdentifier == specParams.ReaderIdentifier) &&
                (!specParams.Type.HasValue || r.RFIDReaderLocationType == specParams.Type.Value) &&
                (!specParams.SchoolId.HasValue || r.SchoolId == specParams.SchoolId.Value) 
            )
        {}
    }
}
