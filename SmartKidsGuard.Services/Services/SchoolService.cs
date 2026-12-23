using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Service.Services
{
    public class SchoolService : ISchoolService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SchoolService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<School> GetByIdAsync(int id)
        {
            var school = await _unitOfWork.Repository<School>().GetByIdAsync(id);

            if (school == null)
                throw new KeyNotFoundException("School not found");

            return school;
        }

        public async Task<IReadOnlyList<School>> GetAllAsync(string? search)
        {
            var schools = await _unitOfWork.Repository<School>().GetAllAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                schools = schools
                    .Where(s => s.Name.Contains(search) || s.Code.Contains(search))
                    .ToList();
            }

            return schools;
        }

        public async Task<School> CreateAsync(School school)
        {
            var repo = _unitOfWork.Repository<School>();
            var existing = await repo.GetAllAsync();

            if (existing.Any(s => s.Name == school.Name))
                throw new Exception("School name already exists");

            if (existing.Any(s => s.Code == school.Code))
                throw new Exception("School code already exists");

            await repo.AddAsync(school);
            await _unitOfWork.CompleteAsync();

            return school;
        }

        public async Task<School> UpdateAsync(int id, School updatedSchool)
        {
            var repo = _unitOfWork.Repository<School>();
            var school = await repo.GetByIdAsync(id);

            if (school == null)
                throw new KeyNotFoundException("School not found");

            var existing = await repo.GetAllAsync();

            if (existing.Any(s => s.Id != id && s.Name == updatedSchool.Name))
                throw new Exception("School name already exists");

            if (existing.Any(s => s.Id != id && s.Code == updatedSchool.Code))
                throw new Exception("School code already exists");

            school.Name = updatedSchool.Name;
            school.Address = updatedSchool.Address;
            school.Code = updatedSchool.Code;
            school.SupportEmail = updatedSchool.SupportEmail;

            repo.Update(school);
            await _unitOfWork.CompleteAsync();
            return school;
        }

        public async Task<OperationResultModel> DeleteAsync(int id)
        {
            var schoolRepo = _unitOfWork.Repository<School>();
            var childRepo = _unitOfWork.Repository<Child>();

            var school = await schoolRepo.GetByIdAsync(id);

            if (school == null)
                throw new KeyNotFoundException("School not found");

            /*var hasChildren = await childRepo.AnyAsync(c => c.SchoolId == id);

            if (hasChildren)
                throw new Exception("Cannot delete school with assigned children");*/

            schoolRepo.Delete(school);
            await _unitOfWork.CompleteAsync();
            return new OperationResultModel
            {
                IsSuccess = true,
                Message = "School is deleted successfully"
            };
        }
    }
}
