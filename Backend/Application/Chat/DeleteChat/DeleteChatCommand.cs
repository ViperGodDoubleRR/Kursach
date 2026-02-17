using System;
using System.Collections.Generic;
using System.Text;

using Contracts.DTO;

using MediatR;

namespace Application.User
{
    public class DeleteChatCommand : IRequest<bool>
    {
        public int ChatId { get; set; }
        public DeleteChatCommand(int id)
        {
            ChatId =id;
        }
    }
}
