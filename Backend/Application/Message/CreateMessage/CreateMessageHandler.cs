using System;
using System.Collections.Generic;
using System.Text;

using Domain.Interface;

using MediatR;

namespace Application.Message
{
    public class CreateMessageHandler:IRequestHandler<CreateMessageCommand,bool>
    {
        private readonly IMessageRepository _messageRepository;
        public CreateMessageHandler(IMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }
        public async Task<bool> Handle(CreateMessageCommand request, CancellationToken cancellationToken) {
            return await _messageRepository.CreateMessage(request.Message,cancellationToken);
        }
    }
}
