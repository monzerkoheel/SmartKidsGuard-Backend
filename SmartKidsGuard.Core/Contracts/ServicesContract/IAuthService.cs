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
    public interface IAuthService
    {
        Task<AuthModel> RegisterAsync(string fullName, string phoneNumber, string password, string? email);
        Task<AuthModel> ConfirmOtpAsync(string phoneNumber, string otp);
        Task<AuthModel> LoginAsync(string phoneNumber, string password);
        Task<AuthModel> RefreshTokenAsync(string refreshToken);
        Task<AuthModel> SendResetPasswordOtpAsync(string phoneNumber);
        public AuthModel VerifyResetPasswordOtp(string phoneNumber, string otp);
        Task<AuthModel> ResetPasswordAsync(string phoneNumber, string resetSessionToken, string newPassword);
        Task<AuthModel> LogoutAsync(string refreshToken);
        Task<bool> UpdateDeviceTokenAsync(string parentId, string deviceToken);


        Task<AuthModel> CreateAdminAsync(string fullName, string phoneNumber, string password, string email);
        Task<Parent> GetUserByPhoneAsync(string phoneNumber);
        Task<bool> DeleteUserByPhoneAsync(string phoneNumber);
    }
}
