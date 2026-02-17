using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.DTO
{
    public class GetUserSetting
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
    }
}
