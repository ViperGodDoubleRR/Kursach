using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.DTO
{
    public class GetMessageChatList
    {
        public List<GetMessageChat> MessageChats { get; set; } = new();
        public class GetMessageChat
        {
            public int MessageId { get; set; }
            public string Text { get; set; } = string.Empty;
            public int UserId { get; set; }
            public DateTime CreateTime { get; set; }
        }

    }

}
