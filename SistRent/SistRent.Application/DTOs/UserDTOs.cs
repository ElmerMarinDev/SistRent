using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace SistRent.Application.DTOs
{

    public record UserResponseDto(
        int IdUser,
        string Role,
        string FullName,
        string Email,
        string Dni,
        bool Status,
        bool MustChangePassword,
        string? ImageUrl,
        DateTimeOffset CreatedAt
    );

 
    public record UserCreateDto(
        int IdRole,
        string FullName,
        string Email,
        string Dni,
        string Phone,
        string Password,
        bool Status,
        IFormFile ImageFile
    );

    public record UserUpdateDto(
        int UserId,
        int IdRole,
        string FullName,
        string Email,
        bool Status,
        string Phone,
        string? ImageSource,
        bool MustChangePassword,
        IFormFile ImageFile
    );

    public record ResetPasswordDto(
    string NewPassword
);









}
