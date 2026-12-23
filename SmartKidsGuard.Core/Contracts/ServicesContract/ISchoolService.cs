using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.ServicesContract
{
    public interface ISchoolService
    {
        Task<School> GetByIdAsync(int id);
        Task<IReadOnlyList<School>> GetAllAsync(string? search);
        Task<School> CreateAsync(School school);
        Task<School> UpdateAsync(int id, School updatedSchool);
        Task<OperationResultModel> DeleteAsync(int id);
    }
}
