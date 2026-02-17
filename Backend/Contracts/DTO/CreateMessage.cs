using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.DTO
{
    public class CreateMessage
    {
        public string Text { get; set; }=string.Empty;
        public int ChatId { get; set; }
        public int UserId {  get; set; }
    }
}
