using System;
using System.Collections.Generic;
using System.Text;

namespace SistRent.Application.DTOs
{
    public record JwtUserDto
    {
        public int IdUser { get; init; }

        public string Email { get; init; } = string.Empty;

        public string FullName { get; init; } = string.Empty;

        public IList<string> Roles { get; init; } = [];
    }
}
