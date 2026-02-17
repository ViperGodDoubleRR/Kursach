using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.DTO
{
    public class ResetPassword
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
