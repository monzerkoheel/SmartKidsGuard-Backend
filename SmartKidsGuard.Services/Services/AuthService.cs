using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;
using SmartKidsGuard.Repository.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SmartKidsGuard.Service.Services
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<Parent> _userManager;
        private readonly SignInManager<Parent> _signInManager;
        private readonly IMemoryCache _memoryCache;
        private readonly ITwilioSmsService _twilioSmsService;
        private readonly AppDbContext _dbContext;

        public AuthService(
            IConfiguration configuration,
            UserManager<Parent> userManager,
            SignInManager<Parent> signInManager,
            IMemoryCache memoryCache,
            ITwilioSmsService twilioSmsService,
            AppDbContext context)
        {
            _configuration = configuration;
            _userManager = userManager;
            _signInManager = signInManager;
            _memoryCache = memoryCache;
            _twilioSmsService = twilioSmsService;
            _dbContext = context;
        }

        public async Task<AuthModel> RegisterAsync(string fullName, string phoneNumber, string password, string? email)
        {
            var user = await _userManager.FindByNameAsync(phoneNumber);

            if (user != null)
            {
                if (user.PhoneNumberConfirmed)
                    return new AuthModel { Status = AuthStatus.AccountAlreadyConfirmed };

                await SendOtpAsync(phoneNumber);
                return new AuthModel { Status = AuthStatus.OtpSent, RequiresOtp = true };
            }
            var newUser = new Parent { };
            if (email != null)
            {
                newUser = new Parent
                {
                    Email = email,
                    FullName = fullName,
                    PhoneNumber = phoneNumber,
                    PhoneNumberConfirmed = false,
                    UserName = phoneNumber,
                };
            }
            else
            {
                newUser = new Parent
                {
                    FullName = fullName,
                    PhoneNumber = phoneNumber,
                    PhoneNumberConfirmed = false,
                    UserName = phoneNumber,
                };
            }
            

            var result = await _userManager.CreateAsync(newUser, password);

            if (!result.Succeeded)
                return new AuthModel { Status = AuthStatus.CreationFailed };
            await _userManager.AddToRoleAsync(newUser, "Parent");
            await SendOtpAsync(phoneNumber);

            return new AuthModel { Status = AuthStatus.OtpSent, RequiresOtp = true };
        }

        public async Task<AuthModel> ConfirmOtpAsync(string phoneNumber, string otp)
        {
            var key = $"OTP_{phoneNumber}";

            if (!_memoryCache.TryGetValue(key, out string? storedOtp))
                return new AuthModel { Status = AuthStatus.OtpExpired, RequiresOtp = true };

            if (storedOtp != otp)
            {
                return new AuthModel { Status = AuthStatus.InvalidOtp, RequiresOtp = true };
            }

            var user = await _userManager.FindByNameAsync(phoneNumber);
            if (user == null)
                return new AuthModel { Status = AuthStatus.InvalidCredentials };

            user.PhoneNumberConfirmed = true;
            await _userManager.UpdateAsync(user);

            _memoryCache.Remove(key);

            var accessToken = await CreateAccessTokenAsync(user);
            var refreshToken = CreateRefreshToken();
            refreshToken.ParentId = user.Id;

            await _dbContext.RefreshTokens.AddAsync(refreshToken);
            await _dbContext.SaveChangesAsync();

            return new AuthModel
            {
                Status = AuthStatus.AccountConfirmed,
                AccessToken = accessToken,
                AccessTokenExpiration = DateTime.UtcNow.AddMinutes(15),
                RefreshToken = refreshToken.Token
            };
        }

        public async Task<AuthModel> LoginAsync(string phoneNumber, string password)
        {
            var user = await _userManager.FindByNameAsync(phoneNumber);

            if (user == null)
                return new AuthModel { Status = AuthStatus.InvalidCredentials };

            var result = await _signInManager.CheckPasswordSignInAsync(user, password, false);

            if (!result.Succeeded)
                return new AuthModel { Status = AuthStatus.InvalidCredentials };

            if (!user.PhoneNumberConfirmed)
            {
                await SendOtpAsync(phoneNumber);
                return new AuthModel { Status = AuthStatus.AccountNotConfirmed, RequiresOtp = true };
            }

            var accessToken = await CreateAccessTokenAsync(user);
            var refreshToken = CreateRefreshToken();
            refreshToken.ParentId = user.Id;

            await _dbContext.RefreshTokens.AddAsync(refreshToken);
            await _dbContext.SaveChangesAsync();

            return new AuthModel
            {
                Status = AuthStatus.LoginSuccess,
                AccessToken = accessToken,
                AccessTokenExpiration = DateTime.UtcNow.AddMinutes(15),
                RefreshToken = refreshToken.Token
            };
        }

        public async Task<AuthModel> RefreshTokenAsync(string refreshToken)
        {
            var existingToken = await _dbContext.RefreshTokens
                .Include(t => t.Parent)
                .FirstOrDefaultAsync(t => t.Token == refreshToken);

            if (existingToken == null)
                return new AuthModel { Status = AuthStatus.InvalidRefreshToken };

            if (!existingToken.IsActive)
                return new AuthModel { Status = AuthStatus.RefreshTokenExpired };

            existingToken.IsRevoked = true;

            var user = existingToken.Parent;

            var newRefreshToken = CreateRefreshToken();
            newRefreshToken.ParentId = user.Id;

            await _dbContext.RefreshTokens.AddAsync(newRefreshToken);

            var newAccessToken = await CreateAccessTokenAsync(user);

            await _dbContext.SaveChangesAsync();

            return new AuthModel
            {
                Status = AuthStatus.LoginSuccess,
                AccessToken = newAccessToken,
                AccessTokenExpiration = DateTime.UtcNow.AddMinutes(15),
                RefreshToken = newRefreshToken.Token
            };
        }

        public async Task<AuthModel> SendResetPasswordOtpAsync(string phoneNumber)
        {
            var user = await _userManager.FindByNameAsync(phoneNumber);
            if (user == null)
                return new AuthModel { Status = AuthStatus.InvalidCredentials };

            await SendRPOtpAsync(phoneNumber);

            return new AuthModel { Status = AuthStatus.PasswordResetOtpSent, RequiresOtp = true };
        }

        public AuthModel VerifyResetPasswordOtp(string phoneNumber, string otp)
        {
            var key = $"RPOTP_{phoneNumber}";

            if (!_memoryCache.TryGetValue(key, out string? storedOtp))
                return new AuthModel { Status = AuthStatus.OtpExpired};

            if (storedOtp != otp)
            {
                return new AuthModel { Status = AuthStatus.InvalidOtp};
            }

            _memoryCache.Remove(key);

            var resetSessionToken = Guid.NewGuid().ToString();
            _memoryCache.Set($"RPSESSION_{phoneNumber}",resetSessionToken,TimeSpan.FromMinutes(5));

            return new AuthModel
            {
                Status = AuthStatus.OtpVerified,
                ResetSessionToken = resetSessionToken
            };
        }

        public async Task<AuthModel> ResetPasswordAsync(string phoneNumber, string resetSessionToken, string newPassword)
        {
            if (!_memoryCache.TryGetValue($"RPSESSION_{phoneNumber}",out string? storedToken) || storedToken != resetSessionToken)
            {
                return new AuthModel { Status = AuthStatus.InvalidOtp };
            }

            var user = await _userManager.FindByNameAsync(phoneNumber);
            if (user == null)
                return new AuthModel { Status = AuthStatus.InvalidCredentials };

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (!result.Succeeded)
                return new AuthModel { Status = AuthStatus.PasswordResetFailed };

            _memoryCache.Remove($"RPSESSION_{phoneNumber}");

            return new AuthModel { Status = AuthStatus.PasswordResetSuccess };
        }

        public async Task<AuthModel> LogoutAsync(string refreshToken)
        {
            var existingToken = await _dbContext.RefreshTokens
                .FirstOrDefaultAsync(t => t.Token == refreshToken);

            if (existingToken == null)
                return new AuthModel { Status = AuthStatus.InvalidRefreshToken };

            if (!existingToken.IsActive)
                return new AuthModel { Status = AuthStatus.RefreshTokenExpired };

            existingToken.IsRevoked = true;

            await _dbContext.SaveChangesAsync();

            return new AuthModel { Status = AuthStatus.LogoutSuccess };
        }

        public async Task<bool> UpdateDeviceTokenAsync(string parentId, string deviceToken)
        {
            var user = await _userManager.FindByIdAsync(parentId);

            if (user == null)
                return false;

            user.DeviceToken = deviceToken;

            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded;
        }


        public async Task<AuthModel> CreateAdminAsync(string fullName, string phoneNumber, string password, string email)
        {
            var user = await _userManager.FindByNameAsync(phoneNumber);

            if (user != null)
            {
                return new AuthModel { Status = AuthStatus.AccountAlreadyConfirmed };
            }

            var newUser = new Parent
                {
                    Email = email,
                    EmailConfirmed = true,
                    FullName = fullName,
                    PhoneNumber = phoneNumber,
                    PhoneNumberConfirmed = true,
                    UserName = phoneNumber,
                };
            var result = await _userManager.CreateAsync(newUser, password);

            if (!result.Succeeded)
                return new AuthModel { Status = AuthStatus.CreationFailed };
            await _userManager.AddToRoleAsync(newUser, "Admin");
            return new AuthModel { Status = AuthStatus.LoginSuccess};
        }

        public async Task<bool> DeleteUserByPhoneAsync(string phoneNumber)
        {
            var user = await _userManager.FindByNameAsync(phoneNumber);

            if (user == null)
                return false;

            var result = await _userManager.DeleteAsync(user);

            return result.Succeeded;
        }


        public async Task<Parent> GetUserByPhoneAsync(string phoneNumber)
        {
            var user = await _userManager.FindByNameAsync(phoneNumber);

            if (user == null)
                throw new KeyNotFoundException();
            return user;
        }

        #region Helping functions
        private bool VerifyOtp(string phoneNumber, string otp)
        {
            var key = $"OTP_{phoneNumber}";

            if (!_memoryCache.TryGetValue(key, out string? storedOtp))
                return false;

            if (storedOtp != otp)
                return false;

            _memoryCache.Remove(key);
            return true;
        }

        private async Task SendOtpAsync(string phoneNumber)
        {
            var cacheKey = $"OTP_{phoneNumber}";

            // Check if OTP already exists and still valid
            if (_memoryCache.TryGetValue(cacheKey, out _))
                return; // Do not send another OTP if one is still active

            var otpCode = GenerateOtp();

            _memoryCache.Set(cacheKey, otpCode, TimeSpan.FromMinutes(5));

            await _twilioSmsService.SendAsync(phoneNumber, otpCode);
        }

        private bool VerifyRPOtp(string phoneNumber, string otp)
        {
            var key = $"RPOTP_{phoneNumber}";

            if (!_memoryCache.TryGetValue(key, out string? storedOtp))
                return false;

            if (storedOtp != otp)
                return false;

            _memoryCache.Remove(key);
            return true;
        }

        private async Task SendRPOtpAsync(string phoneNumber)
        {
            var cacheKey = $"RPOTP_{phoneNumber}";

            // Check if OTP already exists and still valid
            if (_memoryCache.TryGetValue(cacheKey, out _))
                return; // Prevent OTP spamming

            var otpCode = GenerateOtp();

            _memoryCache.Set(cacheKey, otpCode, TimeSpan.FromMinutes(5));

            await _twilioSmsService.SendAsync(phoneNumber, otpCode);
        }

        private string GenerateOtp()
        {
            var bytes = new byte[4];
            RandomNumberGenerator.Fill(bytes);
            int number = BitConverter.ToInt32(bytes, 0) & 0x7fffffff;
            return (number % 10000).ToString("D4");
        }

        private async Task<string> CreateAccessTokenAsync(Parent user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.MobilePhone, user.PhoneNumber!)
            };

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecurityKey"]!));

            var token = new JwtSecurityToken(
                audience: _configuration["JwtSettings:ValidAudience"],
                issuer: _configuration["JwtSettings:ValidIssuer"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha512));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private RefreshToken CreateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var generator = RandomNumberGenerator.Create();
            generator.GetBytes(randomNumber);

            return new RefreshToken
            {
                Token = Convert.ToBase64String(randomNumber),
                ExpirationDate = DateTime.UtcNow.AddDays(30),
                CreatedAt = DateTime.UtcNow
            };
        }

        #endregion
    }
}