using System;
using System.Collections.Generic;
using System.Text;

using Contracts.DTO;

using MediatR;

namespace Application.User
{
    public class CreateChatDirectCommand : IRequest<int>
    {
        public CreateChatDirect chatDirect;
        public CreateChatDirectCommand(CreateChatDirect chatDirect)
        {
            this.chatDirect = chatDirect;
        }
    }
}
