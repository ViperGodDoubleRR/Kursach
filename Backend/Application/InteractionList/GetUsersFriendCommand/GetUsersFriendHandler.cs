
using Contracts.DTO;

using Domain.Interface;

using MediatR;

namespace Application.InteractionList
{
    public class GetUsersFriendHandler:IRequestHandler<GetUsersFriendCommand,GetUserInteractionList>
    {
        private readonly IInteractionListRepository _interactionListRepository;
        public GetUsersFriendHandler(IInteractionListRepository interactionListRepository)
        {
            _interactionListRepository=interactionListRepository;
        }
        public async Task<GetUserInteractionList> Handle(GetUsersFriendCommand request,CancellationToken cancellationToken)
        {
            return await _interactionListRepository.GetUsersFriend(request.MyId,cancellationToken);
        }
    }
}
