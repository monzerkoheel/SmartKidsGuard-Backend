using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using SmartKidsGuard.API.DTOs.Account;
using SmartKidsGuard.API.Error;
using SmartKidsGuard.Core.Contracts.ServicesContract;
using SmartKidsGuard.Core.Models;
using SmartKidsGuard.Core.Service_Response_Model;

using System.Security.Claims;

namespace SmartKidsGuard.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")] // /api/Account/register
        [ProducesResponseType(typeof(RegisterResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        [AllowAnonymous]
        public async Task<ActionResult<RegisterResultDto>> Register (RegisterDto model)
        {
            if (!ModelState.IsValid || model.Password != model.ConfirmPassword) { return BadRequest(new ApiResponse(400)); }
            var InternationalNumber = "+2" + model.PhoneNumber;
            var result = await _authService.RegisterAsync(model.FullName, InternationalNumber, model.Password,model.Email);
            if(result.Status == AuthStatus.CreationFailed) { return BadRequest(new ApiResponse(400));}
            else if (result.Status == AuthStatus.AccountAlreadyConfirmed) 
            { 
                return BadRequest(new ApiValidationErrorResponse()
                {
                    Errors = new string[] { "Account already exists" }
                });
            }
            else if (result.Status == AuthStatus.OtpSent)
            {
                return Ok(new RegisterResultDto()
                {
                    PhoneNumber = model.PhoneNumber,
                    IsOtpSent = true
                });
            }
            else
            {
                return StatusCode(500, new ApiResponse(500));
            }
        }

        [HttpPost("confirm-otp")] // /api/Account/confirmotp
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> ConfirmOtp(OtpDto model)
        {
            if (!ModelState.IsValid) { return BadRequest(new ApiResponse(400)); }
            var InternationalNumber = "+2" + model.PhoneNumber;
            var result = await _authService.ConfirmOtpAsync(InternationalNumber, model.Otp);
            if (result.Status == AuthStatus.OtpExpired) 
            { 
                return BadRequest(new ApiValidationErrorResponse() 
                { 
                    Errors = new string[] { "Otp is Expired" } 
                }); 
            }
            else if (result.Status == AuthStatus.InvalidOtp)
            {
                return BadRequest(new ApiValidationErrorResponse()
                {
                    Errors = new string[] { "Otp is Wrong" }
                });
            }
            else if (result.Status == AuthStatus.InvalidCredentials)
            {
                return NotFound(new ApiResponse(404));
            }
            else if (result.Status == AuthStatus.AccountConfirmed)
            {
                return Ok(new AuthResponseDto()
                {
                    PhoneNumber = InternationalNumber,
                    Token = result.AccessToken,
                    Expiration = result.AccessTokenExpiration,
                    RefreshToken = result.RefreshToken
                });
            }
            else
            {
                return StatusCode(500, new ApiResponse(500));
            }
        }

        [HttpPost("login")] // /api/Account/login
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto model)
        {
            if (!ModelState.IsValid) { return BadRequest(new ApiResponse(400)); }
            var InternationalNumber = "+2" + model.PhoneNumber;
            var result = await _authService.LoginAsync(InternationalNumber,model.Password);
            if(result.Status == AuthStatus.InvalidCredentials) { return Unauthorized(new ApiResponse(401));}
            else if (result.Status == AuthStatus.AccountNotConfirmed) 
            {
                return BadRequest(new ApiValidationErrorResponse()
                {
                    Errors = new string[] { "You need to confirm your account" }
                });
            }
            else if (result.Status == AuthStatus.LoginSuccess)
            {
                return Ok(new AuthResponseDto
                {
                    PhoneNumber = model.PhoneNumber,
                    Token = result.AccessToken,
                    Expiration = result.AccessTokenExpiration,
                    RefreshToken = result.RefreshToken
                });
            }
            else { return StatusCode(500, new ApiResponse(500)); }
        }

        [HttpPost("refresh")]  // /api/Account/refresh
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<AuthResponseDto>> RefreshToken(RefreshTokenDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse(400));

            var result = await _authService.RefreshTokenAsync(model.Token);

            if (result.Status == AuthStatus.InvalidRefreshToken)
                return Unauthorized(new ApiResponse(401));

            if (result.Status == AuthStatus.RefreshTokenExpired)
                return Unauthorized(new ApiResponse(401));

            if (result.Status == AuthStatus.LoginSuccess)
            {
                return Ok(new AuthResponseDto
                {
                    Token = result.AccessToken,
                    Expiration = result.AccessTokenExpiration,
                    RefreshToken = result.RefreshToken
                });
            }

            return StatusCode(500, new ApiResponse(500));
        }

        [HttpPost("forgot-password")] // /api/Account/forgotpassword
        [ProducesResponseType(typeof(RegisterResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        [AllowAnonymous]
        public async Task<ActionResult<RegisterResultDto>> ForgotPassword(ForgotPasswordDto model)
        {
            if (!ModelState.IsValid) { return BadRequest(new ApiResponse(400)); }
            var InternationalNumber = "+2" + model.PhoneNumber;
            var result = await _authService.SendResetPasswordOtpAsync(InternationalNumber);
            if (result.Status == AuthStatus.InvalidCredentials)
            {
                return BadRequest(new ApiResponse(400));
            }
            else if (result.Status == AuthStatus.PasswordResetOtpSent)
            {
                return Ok(new RegisterResultDto()
                {
                    PhoneNumber = model.PhoneNumber,
                    IsOtpSent = true
                });
            }
            else
            {
                return StatusCode(500, new ApiResponse(500));
            }
        }

        [HttpPost("verify-otp")] // /api/Account/verifyotp
        [ProducesResponseType(typeof(VerifyOtpResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        [AllowAnonymous]
        public ActionResult<VerifyOtpResultDto> VerifyOtp(VerifyOtpDto model)
        {
            if (!ModelState.IsValid) { return BadRequest(new ApiResponse(400)); }
            var InternationalNumber = "+2" + model.PhoneNumber;
            var result = _authService.VerifyResetPasswordOtp(InternationalNumber, model.Otp);
            if (result.Status == AuthStatus.OtpExpired)
            {
                return BadRequest(new ApiValidationErrorResponse()
                {
                    Errors = new string[] { "Otp is Expired" }
                });
            }
            if (result.Status == AuthStatus.InvalidOtp)
            {
                return BadRequest(new ApiValidationErrorResponse()
                {
                    Errors = new string[] { " Wrong Otp" }
                });
            }

            if(result.Status == AuthStatus.OtpVerified)
            {
                return Ok(new VerifyOtpResultDto()
                {
                    PhoneNumber = model.PhoneNumber,
                    Token = result.ResetSessionToken
                });
            }
            return StatusCode(500, new ApiResponse(500));
        }

        [HttpPost("reset-password")] // /api/Account/resetpassword
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        [AllowAnonymous]
        public async Task<ActionResult<OperationResultModel>> ResetPassword(ResetPasswordDto model)
        {
            if (!ModelState.IsValid || model.NewPassword != model.NewPasswordConfirm) { return BadRequest(new ApiResponse(400)); }
            var InternationalNumber = "+2" + model.PhoneNumber;
            var result = await _authService.ResetPasswordAsync(InternationalNumber, model.ResetSessionToken,model.NewPassword);
            if (result.Status == AuthStatus.InvalidOtp || result.Status == AuthStatus.PasswordResetFailed)
            {
                return BadRequest(new ApiResponse(400));
            }
            if (result.Status == AuthStatus.InvalidCredentials )
            {
                return Unauthorized(new ApiResponse(401));
            }

            if (result.Status == AuthStatus.PasswordResetSuccess)
            {
                return Ok(new OperationResultModel
                {
                    IsSuccess = true,
                    Message = "Password is reset" 
                });
            }
            return StatusCode(500, new ApiResponse(500));
        }

        [HttpPost("logout")] // /api/Account/logout
        [ProducesResponseType(typeof(OperationResultModel), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<OperationResultModel>> Logout(RefreshTokenDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse(400));

            var result = await _authService.LogoutAsync(model.Token);

            if (result.Status == AuthStatus.InvalidRefreshToken || result.Status == AuthStatus.RefreshTokenExpired)
            {
                return Unauthorized(new ApiResponse(401));
            }

            if (result.Status == AuthStatus.LogoutSuccess) 
            {
                return Ok(new OperationResultModel
                {
                    IsSuccess = true,
                    Message = "Logged out successfully"
                });
            }

            return StatusCode(500, new ApiResponse(500));
        }


        [Authorize]
        [HttpPut("device-token")]
        public async Task<IActionResult> UpdateDeviceToken(DeviceTokenDto model)
        {
            var parentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(parentId))
                return Unauthorized();

            var result = await _authService.UpdateDeviceTokenAsync(parentId, model.DeviceToken);

            if (!result)
                return BadRequest(new ApiResponse(400));

            return Ok(new { message = "Device token updated successfully" });
        }




        [Authorize(Roles = "SuperAdmin")]
        [HttpPost("create-admin")]
        [ApiExplorerSettings(GroupName = "admin")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        public async Task<ActionResult<AuthResponseDto>> CreateAdmin(CreateAdminDto request)
        {
            var InternationalNumber = "+2" + request.PhoneNumber;
            var result = await _authService.CreateAdminAsync(
                request.FullName,
                InternationalNumber,
                request.Password,
                request.Email);

            if (result.Status != AuthStatus.LoginSuccess)
                return BadRequest(result);
            var Response = await _authService.LoginAsync(InternationalNumber, request.Password);
            return Ok(new AuthResponseDto
            {
                PhoneNumber = request.PhoneNumber,
                Token = Response.AccessToken,
                Expiration = Response.AccessTokenExpiration,
                RefreshToken = Response.RefreshToken
            });
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpDelete("delete-user/{phoneNumber}")]
        [ApiExplorerSettings(GroupName = "admin")]
        public async Task<IActionResult> DeleteUser(string phoneNumber)
        {
            var InternationalNumber = "+2" + phoneNumber;
            var isDeleted = await _authService.DeleteUserByPhoneAsync(InternationalNumber);

            if (!isDeleted)
                return NotFound("User not found or deletion failed");

            return Ok("User deleted successfully");
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet("get-user/{phoneNumber}")]
        [ApiExplorerSettings(GroupName = "admin")]
        [ProducesResponseType(typeof(Parent), StatusCodes.Status200OK)]
        public async Task<ActionResult<Parent>> GetFullUser(string phoneNumber)
        {
            var InternationalNumber = "+2" + phoneNumber;
            var user = await _authService.GetUserByPhoneAsync(InternationalNumber);
            return Ok(user);
        }

        [Authorize]
        [HttpGet("my-role")]
        [ApiExplorerSettings(GroupName = "admin")]
        public IActionResult GetMyRole()
        {
            var roles = User.FindAll(ClaimTypes.Role)
                            .Select(r => r.Value)
                            .ToList();

            return Ok(roles);
        }
    }
}
