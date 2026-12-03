using System;
using System.Collections.Generic;
using System.Text;

namespace SistRent.Application.DTOs
{
    public record LoginResponseDto(
     string Token,
     int IdUser,
     string FullName,
     string Email,
     string Role,
     bool MustChangePassword
 );


    public record LoginUserDto(
        string Email,
        string Password
    );

    public record ChangePasswordDto(
        int UserId,
        string CurrentPassword,
        string NewPassword
    );



    public record ForgotPasswordDto(
        string Email
    );

    public record ResetPasswordWithTokenDto(
        string Email,
        string Token,
        string NewPassword,
        string ConfirmPassword
    );

    public record RefreshTokenRequestDto
    {
        public string RefreshToken { get; init; } = string.Empty;
    }

    public record RefreshTokenResponseDto
    {
        public string AccessToken { get; init; } = string.Empty;

        public DateTimeOffset AccessTokenExpiresAt { get; init; }

        public string RefreshToken { get; init; } = string.Empty;

        public DateTimeOffset RefreshTokenExpiresAt { get; init; }
    }


    public record LoginTokenDto
    {
        public string AccessToken { get; init; } = string.Empty;

        public DateTimeOffset ExpiresAt { get; init; }
    }


}
