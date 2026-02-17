using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.DTO
{
    public class GetUserInteractionList
    {
        public List<GetUserInteraction> GetUsersInteractionList { get; set; } = new();
        public class GetUserInteraction
        {
            public int MyId { get; set; }
            public string Login { get; set; }=string.Empty;
            public string? UserTag {  get; set; }
        }
    }
}
