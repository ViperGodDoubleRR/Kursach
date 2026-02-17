using System;
using System.Collections.Generic;
using System.Text;

using Domain.Interface;

using MediatR;

namespace Application.Message
{
    public class DeleteMessageHandler:IRequestHandler<DeleteMessageCommand,bool>
    {
        private readonly IMessageRepository _messageRepository;
        public DeleteMessageHandler(IMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }
        public async Task<bool> Handle(DeleteMessageCommand request, CancellationToken cancellationToken) {
            return await _messageRepository.DeleteMessage(request.MessageId,cancellationToken);
        }
    }
}
