using System;
using System.Collections.Generic;
using System.Text;

using Contracts.DTO;

using Domain.Interface;

using MediatR;

namespace Application.Chat
{
    public class GetChatAllHandler:IRequestHandler<GetChatAllCommand,GetChatAll>
    {
        private readonly IChatRepository _chatRepository;
        public GetChatAllHandler(IChatRepository chatRepository)
        {
            _chatRepository=chatRepository;
        }
        public async Task<GetChatAll> Handle(GetChatAllCommand request, CancellationToken cancellationToken)
        {
            return await _chatRepository.GetChatAll(request.UserId,cancellationToken);

        }
    }
}
