using System;
using System.Collections.Generic;
using System.Text;

using Contracts.DTO;

using Domain.Interface;

using MediatR;

namespace Application.Message
{
    public class GetMessageChatHandler:IRequestHandler<GetMessageChatCommand, GetMessageChatList>
    {
        private readonly IMessageRepository _messageRepository;
        public GetMessageChatHandler(IMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }
        public async Task<GetMessageChatList> Handle(GetMessageChatCommand request, CancellationToken cancellationToken) {
            return await _messageRepository.GetMessageChat(request.Id,cancellationToken);
        }
    }
}
