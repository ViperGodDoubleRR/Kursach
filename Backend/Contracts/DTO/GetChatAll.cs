using System;
using System.Collections.Generic;

namespace Contracts.DTO
{
    public class GetChatAll
    {
        public List<ChatDto> Chats { get; set; } = new();

        public class ChatDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public List<int> UserIds { get; set; } = new();
            public DateTime CreatedAt { get; set; }
        }
    }
}
