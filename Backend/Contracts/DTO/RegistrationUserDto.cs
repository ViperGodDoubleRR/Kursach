using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.DTO
{
    public class RegistrationUserDto
    {
        public string Email { get; set; } = null!; 
        public string Login { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? Description { get; set; }
        public string? TagUser { get; set; }
    }
}
