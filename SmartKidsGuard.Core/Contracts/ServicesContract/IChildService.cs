using SmartKidsGuard.Core.Contracts.Specifications.Child_Specifications;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.ServicesContract
{
    public interface IChildService
    {
        Task<Child> AddChildAsync(string parentId, string FullName, int Age, int SchoolId, string SecurityKey);
        Task<Child> UpdateChildAsync(int ChildId, string? FullName, int? Age, DateOnly? BirthDate, string? Grade);
        Task<Child> GetChildByIdAsync(int childId);
        Task<Child> GetChildByStudentIdAsync(string StudentId);
        Task<IReadOnlyList<Child>> GetParentChildrenAsync(string parentId);
        Task<IReadOnlyList<Child>> GetParentFullChildrenAsync(string parentId);
        Task<bool> DeleteChildAsync(int childId);
        Task<OperationResultModel> PairChildAsync(string StudentId, string SecurityKey, string parentId);
        Task<OperationResultModel> UnpairParentAsync(string parentId, int childId);
        Task<bool> CheckAuthorizationAsync(int childId,string parentId);
        Task<School> GetSchoolAdminsPhonesByChildIdAsync(int childId);
        Task<bool> DeleteChildImageAsync(int childId);
        Task<IReadOnlyList<Notification>> GetChildNotificationsAsync(int childId);
        Task<PaginationModel<Child>> GetAllChildrenAsync(ChildSpecParams specParams);
        //Task<IReadOnlyList<Child>> GetChildrenBySchoolAsync(int schoolId);
        Task<IReadOnlyList<Child>> GetChildrenWithoutParentAsync();
        Task<ChildStatus> GetChildStatusByStudentIdAsync(string childStudId);
        Task<ChildStatus> GetChildStatusByChildIdAsync(int childId);
        Task<OperationResultModel> GetChildImageAsync(int childId);
        Task<OperationResultModel> UploadChildImageAsync(int childId, string imageUrl);
    }
}
