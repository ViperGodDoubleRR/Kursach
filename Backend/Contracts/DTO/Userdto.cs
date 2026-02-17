using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.DTO
{
    public class Userdto
    {
        public string? Login { get; set; }
        public string? Password { get; set; }
        public string? Description { get; set; }
        public string Email { get; set; } = null!;
        public string? TagUser { get; set; }
    }
}
