using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;

namespace SmartKidsGuard.Service.Services
{
    public class ParentService : IParentService
    {
        private readonly UserManager<Parent> _userManager;
        public ParentService(UserManager<Parent> userManager)
        {
            _userManager = userManager;
        }
        public async Task<Parent> EditParentDataAsync(string Id, string? FullName, string? Email,string? Address, string? Relation,string? ImageUrl)
        {
            var parent = await _userManager.FindByIdAsync(Id);
            if (parent == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            if (!string.IsNullOrWhiteSpace(FullName))
            {
                parent.FullName = FullName;
            }

            if (!string.IsNullOrWhiteSpace(ImageUrl))
            {
                parent.ImageUrl = ImageUrl;
            }

            if (!string.IsNullOrWhiteSpace(Email))
            {
                parent.Email = Email;
            }
            
            if (!string.IsNullOrWhiteSpace(Address))
            {
                parent.Address = Address;
            }
            
            if (!string.IsNullOrWhiteSpace(Relation))
            {
                parent.Relation = Relation;
            }


            var result = await _userManager.UpdateAsync(parent);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Failed to update user profile");
            }
            parent.PhoneNumber = parent.PhoneNumber.Substring(2);
            return parent;
        }

        public async Task<OperationResultModel> DeleteParentImageAsync(string parentId)
        {
            var parent = await _userManager.FindByIdAsync(parentId);
            if (parent == null)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "User Not Found"
                };
            }
            var ImageUrl = parent.ImageUrl;
            parent.ImageUrl = null;
            var result = await _userManager.UpdateAsync(parent);
            if (!result.Succeeded)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Failed to update notification settings"
                };
            }
            return new OperationResultModel
            {
                IsSuccess = true,
                Message = ImageUrl
            };
        }

        public async Task<Parent> GetParentDataAsync(string parentId)
        {
            var parent = await _userManager.FindByIdAsync(parentId);
            if (parent == null)
            {
                throw new KeyNotFoundException("User not found");
            }
            parent.PhoneNumber = parent.PhoneNumber.Substring(2);
            return parent;
        }

        public async Task<OperationResultModel> SetNotificationsEnabledAsync(string parentId, bool isEnabled, string deviceToken)
        {
            var parent = await _userManager.FindByIdAsync(parentId);
            if (parent == null) 
            { 
                return new OperationResultModel 
                {
                    IsSuccess = false, 
                    Message = "User Not Found"
                }; 
            }
            if (deviceToken is not null)
            {
                parent.DeviceToken = deviceToken;
            }
            parent.IsNotificationsEnabled = isEnabled;
            var result = await _userManager.UpdateAsync(parent);
            if (!result.Succeeded)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Failed to update notification settings"
                };
            }
            string notificationsStatus = "Disabled";
            if (isEnabled) 
            { 
                notificationsStatus = "Enabled"; 
            }
            return new OperationResultModel 
            { 
                IsSuccess = true, 
                Message = $"Notifications have been {notificationsStatus}" 
            }; 
        }

        public async Task<OperationResultModel> SetReportsEnabledAsync(string parentId, bool isEnabled)
        {
            var parent = await _userManager.FindByIdAsync(parentId);
            if (parent == null) 
            { 
                return new OperationResultModel 
                { 
                    IsSuccess = false, 
                    Message = "User Not Found" 
                }; 
            }
            if (isEnabled && string.IsNullOrWhiteSpace(parent.Email)) 
            {
                return new OperationResultModel 
                { 
                    IsSuccess = false, 
                    Message = "Please add an email address to enable reports" 
                }; 
            }
            parent.IsReportsEnabled = isEnabled;
            var result = await _userManager.UpdateAsync(parent);
            if (!result.Succeeded)
            {
                return new OperationResultModel
                {
                    IsSuccess = false,
                    Message = "Failed to update reports settings"
                };
            }
            string reportsStatus = "Disabled";
            if (isEnabled) { 
                reportsStatus = "Enabled"; 
            }
            return new OperationResultModel 
            { 
                IsSuccess = true,
                Message = $"Reports have been {reportsStatus}" 
            };
        }

        public async Task<IReadOnlyList<Parent>> GetAllParentsAsync()
        {
            var parents = _userManager.Users.ToList();

            return parents;
        }

        public async Task<Parent> GetParentByIdAsync(string parentId)
        {
            var parent = await _userManager.FindByIdAsync(parentId);

            if (parent == null)
                throw new KeyNotFoundException("Parent not found");

            return parent;
        }
    }
}
