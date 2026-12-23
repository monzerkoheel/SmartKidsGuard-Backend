using Microsoft.AspNetCore.Identity;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Contracts.ServicesContract
{
    public interface IParentService
    {
        Task<Parent> GetParentDataAsync(string parentId);
        Task<Parent> EditParentDataAsync(string Id, string? FullName, string? Email, string? Address, string? Relation, string? ImageUrl);
        Task<OperationResultModel> DeleteParentImageAsync(string parentId);
        Task<OperationResultModel> SetNotificationsEnabledAsync(string parentId, bool isEnabled, string deviceToken);
        Task<OperationResultModel> SetReportsEnabledAsync(string parentId, bool isEnabled);
        Task<IReadOnlyList<Parent>> GetAllParentsAsync();
        Task<Parent> GetParentByIdAsync(string parentId);
    }
}
