using System;
using System.Collections.Generic;
using System.Text;

using Contracts.DTO;

namespace Domain.Interface
{
    public interface IInteractionListRepository
    {
        Task<string> ToggleFriend(InteractionFriend list, CancellationToken cancellationToken);
        Task<string> ToggleBlackList(InteractionFriend list, CancellationToken cancellationToken);
        Task<GetUserInteractionList> GetUsersFriend(int id,CancellationToken cancellationToken);
    }
}

