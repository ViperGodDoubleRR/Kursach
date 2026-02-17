using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.DTO
{
    public class ChangeMessage
    {
        public int MessageId { get; set; }
        public string Text { get; set; }=string.Empty;
    }
}
