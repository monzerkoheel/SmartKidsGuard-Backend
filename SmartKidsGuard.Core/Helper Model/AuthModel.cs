using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Service_Response_Model
{
    public enum AuthStatus
    {
        // Register
        AccountAlreadyConfirmed,
        OtpSent,
        CreationFailed,

        // OTP
        InvalidOtp,
        OtpExpired,
        AccountConfirmed,

        // Login
        InvalidCredentials,
        AccountNotConfirmed,
        LoginSuccess,

        // Password
        PasswordResetOtpSent,
        PasswordResetSuccess,
        PasswordResetFailed,

        // Refresh
        InvalidRefreshToken,
        RefreshTokenExpired,
        RefreshTokenRevoked,

        // Reset Password
        OtpVerified,

        // Logout
        LogoutSuccess
    }

    public class AuthModel
    {
        public AuthStatus Status { get; set; }
        public bool RequiresOtp { get; set; }
        public string? AccessToken { get; set; }
        public DateTime? AccessTokenExpiration { get; set; }
        public string? RefreshToken { get; set; }
        public string? ResetSessionToken { get; set; }
    }
}

