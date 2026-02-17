using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.DTO
{
    public class UpdateUser
    {
        public int Id { get; set; }
        public string? Login { get; set; }
        public string? TagUser { get; set; }
        public string? Description { get; set; }
    }
}
