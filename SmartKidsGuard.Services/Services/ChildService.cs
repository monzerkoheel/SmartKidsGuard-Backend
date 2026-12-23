using Microsoft.AspNetCore.Identity;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Contracts.Specifications;
using SmartKidsGuard.Core.Contracts.Specifications.Child_Specifications;
using SmartKidsGuard.Core.Contracts.UnitOfWorkContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Service.Services
{
    public class ChildService : IChildService
    {
        private readonly IUnitOfWork _unitOfWork;
        public ChildService(IUnitOfWork unitOfWork) 
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<Child> AddChildAsync(string parentId, string FullName, int Age, int SchoolId, string SecurityKey)
        {
            var spec = new BaseSpecification<Device>(d => d.SecurityKey == SecurityKey);
            var devices = await _unitOfWork.Repository<Device>().ListAsync(spec);
            var device = devices.FirstOrDefault();
            if (device == null || device.ChildId != null || device.SchoolId == null)
            {
                throw new Exception("Invalid Security Key");
            }
            if (device.SchoolId != SchoolId)
            {
                throw new Exception("Invalid Data");
            }
            var school = await _unitOfWork.Repository<School>().GetByIdAsync(device.SchoolId ?? 0);
            var studenId = GenerateStudentId(school.Code);
            var newchild = new Child
            {
                FullName = FullName,
                Age = Age,
                SchoolId = SchoolId,
                StudentId = studenId
            };
            var currentChild = await _unitOfWork.Repository<Child>().AddAsync(newchild);
            await _unitOfWork.CompleteAsync();
            var childStatus =  await _unitOfWork.Repository<ChildStatus>().AddAsync(new ChildStatus { ChildId = currentChild.Id});
            await _unitOfWork.CompleteAsync();
            device.ChildId = currentChild.Id;
            device.Status = DeviceState.Active;
            currentChild.ChildStatusId = childStatus.Id;
            _unitOfWork.Repository<Child>().Update(currentChild);
            _unitOfWork.Repository<Device>().Update(device);
            await _unitOfWork.Repository<ParentChild>().AddAsync(new ParentChild { ChildId = currentChild.Id,ParentId = parentId });
            await _unitOfWork.CompleteAsync();
            var childSpec = new BaseSpecification<Child>(c => c.Id == currentChild.Id);
            childSpec.AddInclude(c => c.School);
            var child = (await _unitOfWork.Repository<Child>().ListAsync(childSpec)).FirstOrDefault();
            return child;
        }
        public async Task<Child> UpdateChildAsync(int ChildId, string? FullName, int? Age, DateOnly? BirthDate, string? Grade)
        {
            var childSpec = new BaseSpecification<Child>(c => c.Id == ChildId);
            childSpec.AddInclude(c => c.School);

            var child = (await _unitOfWork.Repository<Child>().ListAsync(childSpec)).FirstOrDefault();
            if (child == null)
            {
                throw new KeyNotFoundException("Child not found");
            }

            if (!string.IsNullOrWhiteSpace(FullName))
            {
                child.FullName = FullName;
            }

            if (Age != null)
            {
                child.Age = Age.Value;
            }

            if (BirthDate != null)
            {
                child.BirthDate = BirthDate;
            }

            if (!string.IsNullOrWhiteSpace(Grade))
            {
                child.Grade = Grade;
            }
            _unitOfWork.Repository<Child>().Update(child);
            var result = await _unitOfWork.CompleteAsync();
            
            return child;
        }
        public async Task<Child> GetChildByIdAsync(int childId)
        {
            var childSpec = new BaseSpecification<Child>(c => c.Id == childId);
            childSpec.AddInclude(c => c.School);
            var child = (await _unitOfWork.Repository<Child>().ListAsync(childSpec)).FirstOrDefault();
            if (child == null)
                throw new KeyNotFoundException("Child not found");

            return child;
        }
        public async Task<Child> GetChildByStudentIdAsync(string StudentId)
        {
            var spec = new BaseSpecification<Child>(c => c.StudentId == StudentId);
            spec.AddInclude(c => c.School);
            var child = (await _unitOfWork.Repository<Child>().ListAsync(spec)).FirstOrDefault();
            if (child == null)
                throw new KeyNotFoundException("Child not found");

            return child;
        }
        public async Task<bool> DeleteChildAsync(int childId)
        {
            var child = await _unitOfWork.Repository<Child>().GetByIdAsync(childId);

            if (child == null)
                throw new KeyNotFoundException("Child not found");

            var device = (await _unitOfWork.Repository<Device>()
                .ListAsync(new BaseSpecification<Device>(d => d.ChildId == childId)))
                .FirstOrDefault();

            if (device != null)
            {
                device.ChildId = null;
                _unitOfWork.Repository<Device>().Update(device);
            }

            var spec = new BaseSpecification<ParentChild>(pc => pc.ChildId == childId);
            var parentRelations = await _unitOfWork.Repository<ParentChild>().ListAsync(spec);
            foreach (var childRelation in parentRelations) 
            {
                _unitOfWork.Repository<ParentChild>().Delete(childRelation);
            }

            _unitOfWork.Repository<Child>().Delete(child);

            var result = await _unitOfWork.CompleteAsync();
            if (result == 0)
                return false;
            return true;
        }
        public async Task<IReadOnlyList<Child>> GetParentChildrenAsync(string parentId)
        {
            var relations = await _unitOfWork.Repository<ParentChild>()
                .ListAsync(new BaseSpecification<ParentChild>(x => x.ParentId == parentId));

            var childrenIds = relations.Select(x => x.ChildId).ToList();

            var spec = new BaseSpecification<Child>(x => childrenIds.Contains(x.Id));
            spec.AddInclude(c => c.School);
            var children = await _unitOfWork.Repository<Child>()
                .ListAsync(spec);

            return children;
        }
        public async Task<IReadOnlyList<Child>> GetParentFullChildrenAsync(string parentId)
        {
            var relations = await _unitOfWork.Repository<ParentChild>()
                .ListAsync(new BaseSpecification<ParentChild>(x => x.ParentId == parentId));

            var childrenIds = relations.Select(x => x.ChildId).ToList();

            var chilSpec = new BaseSpecification<Child>(x => childrenIds.Contains(x.Id));
            chilSpec.AddInclude(c => c.School);
            chilSpec.AddInclude(c => c.ChildStatus);
            var children = await _unitOfWork.Repository<Child>().ListAsync(chilSpec);

            return children;
        }
        public async Task<OperationResultModel> PairChildAsync(string studentId, string securityKey, string parentId)
        {
            var childSpec = new BaseSpecification<Child>(c => c.StudentId == studentId);
            var child = (await _unitOfWork.Repository<Child>().ListAsync(childSpec)).FirstOrDefault();

            if (child == null)
                throw new KeyNotFoundException("Child not found");

            var deviceSpec = new BaseSpecification<Device>(d => d.SecurityKey == securityKey);
            var device = (await _unitOfWork.Repository<Device>().ListAsync(deviceSpec)).FirstOrDefault();

            if (device == null)
                throw new KeyNotFoundException("Device not found");

            if (device.ChildId != child.Id)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Device is not paired with this child"
                };
            }

            var relationSpec = new BaseSpecification<ParentChild>(
                pc => pc.ParentId == parentId && pc.ChildId == child.Id);

            var existingRelation = (await _unitOfWork.Repository<ParentChild>()
                .ListAsync(relationSpec)).FirstOrDefault();

            if (existingRelation != null)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Parent already linked to this child"
                };
            }

            await _unitOfWork.Repository<ParentChild>().AddAsync(new ParentChild
            {
                ParentId = parentId,
                ChildId = child.Id
            });

            var result = await _unitOfWork.CompleteAsync();

            if (result == 0)
                throw new Exception("Server error");

            return new OperationResultModel
            {
                IsSuccess = true,
                Message = "Parent linked to child successfully"
            };
        }
        public async Task<OperationResultModel> UnpairParentAsync(string parentId, int childId)
        {
            var spec = new BaseSpecification<ParentChild>(
                pc => pc.ParentId == parentId && pc.ChildId == childId);

            var relation = (await _unitOfWork.Repository<ParentChild>()
                .ListAsync(spec)).FirstOrDefault();

            if (relation == null)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Relation not found"
                };
            }

            _unitOfWork.Repository<ParentChild>().Delete(relation);

            var result = await _unitOfWork.CompleteAsync();

            if (result == 0)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Server error"
                };
            }

            return new OperationResultModel
            {
                IsSuccess = true,
                Message = "Parent unpaired successfully"
            };
        }
        public async Task<bool> CheckAuthorizationAsync(int childId, string parentId)
        {
            var relationSpec = new BaseSpecification<ParentChild>(x => x.ParentId == parentId && x.ChildId == childId);

            var relation = (await _unitOfWork.Repository<ParentChild>()
                .ListAsync(relationSpec)).FirstOrDefault();

            if (relation == null)
            {
                return false;
            }
            return true;
        }
        public async Task<bool> DeleteChildImageAsync(int childId)
        {
            var child = await _unitOfWork.Repository<Child>().GetByIdAsync(childId);
            child.ImageUrl = null;
            _unitOfWork.Repository<Child>().Update(child);
            var result = await _unitOfWork.CompleteAsync();
            if (result == 0)
            {
                return false;
            }
            return true;
        }
        public async Task<School> GetSchoolAdminsPhonesByChildIdAsync(int childId)
        {
            var child = await _unitOfWork.Repository<Child>().GetByIdAsync(childId);

            if (child == null)
                throw new KeyNotFoundException("Child not found");

            var school = await _unitOfWork.Repository<School>().GetByIdAsync(child.SchoolId);
            if (school == null)
                throw new KeyNotFoundException("School not found");
            return school;
        }
        public async Task<IReadOnlyList<Notification>> GetChildNotificationsAsync(int childId)
        {
            var spec = new BaseSpecification<Notification>(n => n.ChildId == childId);

            spec.AddOrderByDes(n => n.CreatedAt);

            return await _unitOfWork.Repository<Notification>().ListAsync(spec);
        }


        private string GenerateStudentId (string schoolCade)
        {
            var bytes = new byte[4];
            RandomNumberGenerator.Fill(bytes);
            int number = BitConverter.ToInt32(bytes, 0) & 0x7fffffff;
            var id = (number % 10000).ToString("D4");
            return $"{schoolCade}{DateTime.UtcNow:yyyy}0{id}";
        }


        public async Task<PaginationModel<Child>> GetAllChildrenAsync(ChildSpecParams specParams)
        {
            var spec = new ChildWithSchoolSpecification(specParams);
            spec.AddInclude(c => c.School);
            var countSpec = new ChildCountSpecification(specParams);

            var children = await _unitOfWork.Repository<Child>().ListAsync(spec);
            var totalCount = await _unitOfWork.Repository<Child>().CountAsync(countSpec);

            return new PaginationModel<Child>(
                specParams.PageIndex,
                specParams.PageSize,
                totalCount,
                children
            );
        }

        /*public async Task<IReadOnlyList<Child>> GetChildrenBySchoolAsync(int schoolId)
        {
            var spec = new BaseSpecification<Child>(c => c.SchoolId == schoolId);
            spec.AddInclude(c => c.School);
            var children = await _unitOfWork.Repository<Child>().ListAsync(spec);


            return children;
        }*/


        public async Task<IReadOnlyList<Child>> GetChildrenWithoutParentAsync()
        {
            var relations = await _unitOfWork.Repository<ParentChild>()
                .ListAsync(new BaseSpecification<ParentChild>());

            var linkedIds = relations.Select(r => r.ChildId).ToList();

            var spec = new BaseSpecification<Child>(c => !linkedIds.Contains(c.Id));
            spec.AddInclude(c => c.School);
            var children = await _unitOfWork.Repository<Child>().ListAsync(spec);
            return children;
        }


        public async Task<ChildStatus> GetChildStatusByStudentIdAsync(string childStudId)
        {
            var chilfSpec = new BaseSpecification<Child>(c => c.StudentId == childStudId);
            var child = (await _unitOfWork.Repository<Child>().ListAsync(chilfSpec)).FirstOrDefault();
            if (child == null)
                throw new KeyNotFoundException("Child not found");


            var status = (await _unitOfWork.Repository<ChildStatus>()
                .ListAsync(new BaseSpecification<ChildStatus>(s => s.ChildId == child.Id)))
                .FirstOrDefault();

            if (status == null)
                throw new KeyNotFoundException("Status not found");

            return status;
        }

        public async Task<ChildStatus> GetChildStatusByChildIdAsync(int childId)
        {
            var status = (await _unitOfWork.Repository<ChildStatus>()
                .ListAsync(new BaseSpecification<ChildStatus>(s => s.ChildId == childId)))
                .FirstOrDefault();

            if (status == null)
                throw new KeyNotFoundException("Status not found");

            return status;
        }
        public async Task<OperationResultModel> GetChildImageAsync(int childId)
        {
            var child = await _unitOfWork.Repository<Child>().GetByIdAsync(childId);
            if (child == null || child.ImageUrl == null)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = null
                };
            }   
            else
            {
                return new OperationResultModel
                {
                    IsSuccess = true,
                    Message = child.ImageUrl
                };
            }
        }

        public async Task<OperationResultModel> UploadChildImageAsync(int childId, string imageUrl)
        {
            var child = await _unitOfWork.Repository<Child>().GetByIdAsync(childId);
            if (child == null)
            {
                throw new KeyNotFoundException("Child Not Found");
            }
            else
            {
                child.ImageUrl = imageUrl;
                _unitOfWork.Repository<Child>().Update(child);
                var r = await _unitOfWork.CompleteAsync();
                return new OperationResultModel
                {
                    IsSuccess = r > 0,
                    Message = child.ImageUrl
                };
            }
        }
    }
}
