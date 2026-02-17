using System;
using System.Collections.Generic;
using System.Text;

using Contracts.DTO;

using Domain.Interface;

using MediatR;

namespace Application.Message
{
    public class ChangeMessageHandler:IRequestHandler<ChangeMessageCommand, bool>
    {
        private readonly IMessageRepository _messageRepository;
        public ChangeMessageHandler(IMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }
        public async Task<bool> Handle(ChangeMessageCommand request, CancellationToken cancellationToken) {
            return await _messageRepository.ChangeMessage(request.Message,cancellationToken);
        }
    }
}
