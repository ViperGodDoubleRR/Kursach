using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.DTO
{
    public class ChangeEmail
    {
        public string OldEmail { get; set; }=string.Empty;
        public string NewEmail { get; set; }=string.Empty;
        public int NewCode {  get; set; }
    }
}

