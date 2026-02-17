using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Contracts.DTO
{
    public class GetUser
    {
        public int Id { get; set; }
        public string? Login { get; set; }
        public string? Description { get; set; }
        public string? TagUser { get; set; }
    }
}
