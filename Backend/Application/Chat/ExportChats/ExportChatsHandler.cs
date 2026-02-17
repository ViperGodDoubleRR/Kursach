using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

using Contracts.DTO;

using Domain.Interface;

using MediatR;

namespace Application.Chat
{
    public class ExportChatsHandler:IRequestHandler<ExportChatsCommand,ExportChatsList>
    {
        private readonly IChatRepository _chatRepository;
        public ExportChatsHandler(IChatRepository chatRepository)
        {
            _chatRepository = chatRepository;
        }
        public async Task<ExportChatsList> Handle(ExportChatsCommand request,CancellationToken cancellationToken)
        {
            return await _chatRepository.ExportChats(request.UserId, cancellationToken);
        }
    }
}
