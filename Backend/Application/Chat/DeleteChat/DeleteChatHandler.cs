using System;
using System.Collections.Generic;
using System.Text;

using Domain.Interface;

using MediatR;

namespace Application.User
{
    public class DeleteChatHandler : IRequestHandler<DeleteChatCommand, bool>
    {
        private readonly IChatRepository _chatRepository;
        public DeleteChatHandler(IChatRepository chatRepository)
        {
            _chatRepository = chatRepository;
        }
        public async Task<bool> Handle(DeleteChatCommand request, CancellationToken cancellation)
        {
            return await _chatRepository.DeleteChat(request.ChatId,cancellation);
        }
    }
}
