using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.Specifications.Child_Specifications
{
    public class ChildWithSchoolSpecification : BaseSpecification<Child>
    {
        public ChildWithSchoolSpecification(ChildSpecParams specParams)
            : base(c =>
                (string.IsNullOrEmpty(specParams.Search) ||
                 c.FullName.ToLower().Contains(specParams.Search.ToLower()) ||
                 c.StudentId.ToLower().Contains(specParams.Search.ToLower()))
                &&
                (!specParams.SchoolId.HasValue || c.SchoolId == specParams.SchoolId)
            )
        {
            AddOrderBy(c => c.FullName);

            ApllayPagination(
                specParams.PageSize * (specParams.PageIndex - 1),
                specParams.PageSize
            );
        }
    }
}
