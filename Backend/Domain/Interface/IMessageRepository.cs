using System;
using System.Collections.Generic;
using System.Text;

using Contracts.DTO;

namespace Domain.Interface
{
    public interface IMessageRepository
    {
        Task<bool> CreateMessage(CreateMessage message, CancellationToken cancellationToken);
        Task<GetMessageChatList> GetMessageChat(int id,CancellationToken cancellationToken = default);
        Task<bool> ClearMessage(int ChatId,CancellationToken cancellationToken=default);
        Task<bool> DeleteMessage(int MessageId, CancellationToken cancellationToken = default);
        Task<bool> ChangeMessage(ChangeMessage message, CancellationToken cancellationToken = default);
    }
}
