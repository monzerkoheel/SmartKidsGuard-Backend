using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.Specifications.Device_Specifications
{
    public class DeviceSpecification : BaseSpecification<Device>
    {
        public DeviceSpecification(DeviceSpecParams specParams)
            : base(d =>
                (string.IsNullOrEmpty(specParams.SerialNumber) || d.SerialNumber == specParams.SerialNumber) &&
                (string.IsNullOrEmpty(specParams.DeviceIdentifier) || d.DeviceIdentifier == specParams.DeviceIdentifier) &&
                (!specParams.Status.HasValue || d.Status == specParams.Status.Value) &&
                (!specParams.SchoolId.HasValue || d.SchoolId == specParams.SchoolId.Value) &&
                (!specParams.ChildId.HasValue || d.ChildId == specParams.ChildId.Value) &&
                (!specParams.ManufactureDateFrom.HasValue || d.ManufactureDate >= specParams.ManufactureDateFrom.Value) &&
                (!specParams.ManufactureDateTo.HasValue ||  d.ManufactureDate <= specParams.ManufactureDateTo.Value)
            )
        {
            if (!string.IsNullOrEmpty(specParams.Sort))
            {
                switch (specParams.Sort.ToLower())
                {
                    case "serial":
                        AddOrderBy(d => d.SerialNumber);
                        break;

                    case "serialdesc":
                        AddOrderByDes(d => d.SerialNumber);
                        break;

                    case "date":
                        AddOrderBy(d => d.ManufactureDate);
                        break;

                    case "datedesc":
                        AddOrderByDes(d => d.ManufactureDate);
                        break;
                    default:
                        AddOrderBy(d => d.Id);
                        break;
                }
            }
            else
            {
                AddOrderBy(d => d.Id);
            }

            ApllayPagination(
                skip: (specParams.PageIndex - 1) * specParams.PageSize,
                take: specParams.PageSize
            );
        }
    }
}
