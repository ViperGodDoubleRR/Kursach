using System;
using System.Collections.Generic;
using System.Text;

using Domain.Interface;

using MediatR;

namespace Application.Message
{
    public class ClearMessageHandler:IRequestHandler<ClearMessageCommand,bool>
    {
        private readonly IMessageRepository _messageRepository;
        public ClearMessageHandler(IMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }
        public async Task<bool> Handle(ClearMessageCommand request, CancellationToken cancellationToken) {
            return await _messageRepository.ClearMessage(request.ChatId,cancellationToken);
        }
    }
}
