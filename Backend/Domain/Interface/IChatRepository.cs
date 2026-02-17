using System;
using System.Collections.Generic;
using System.Text;

using Contracts.DTO;

namespace Domain.Interface
{
    public interface IChatRepository
    {
        Task<int> CreateChatDirect(CreateChatDirect chatDirect, CancellationToken cancellationToken);
        Task<GetChatAll> GetChatAll(int UserId,CancellationToken cancellationToken = default);
        Task<bool> DeleteChat(int ChatId, CancellationToken cancellationToken = default);
        Task<ExportChatsList> ExportChats(int UserId, CancellationToken cancellationToken = default);
    }
}

