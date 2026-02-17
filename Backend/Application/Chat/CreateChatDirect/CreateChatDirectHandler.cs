using System;
using System.Collections.Generic;
using System.Text;

using Domain.Interface;

using MediatR;

namespace Application.User
{
    public class CreateChatDirectHandler : IRequestHandler<CreateChatDirectCommand, int>
    {
        private readonly IChatRepository _chatRepository;
        public CreateChatDirectHandler(IChatRepository chatRepository)
        {
            _chatRepository = chatRepository;
        }
        public async Task<int> Handle(CreateChatDirectCommand request, CancellationToken cancellation)
        {
            return await _chatRepository.CreateChatDirect(request.chatDirect,cancellation);
        }
    }
}
