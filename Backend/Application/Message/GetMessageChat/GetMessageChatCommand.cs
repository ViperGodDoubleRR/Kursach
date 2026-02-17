using System;
using System.Collections.Generic;
using System.Text;
using Contracts.DTO;
using MediatR;

namespace Application.Message
{
    
    public class GetMessageChatCommand:IRequest<GetMessageChatList>
    {
        public int Id {  get; set; }
        public GetMessageChatCommand(int id) { 
            Id = id;
        }
    }
}
