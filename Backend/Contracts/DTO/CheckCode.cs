using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.DTO
{
    public class CheckCode
    {
        public string Email { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }
}
