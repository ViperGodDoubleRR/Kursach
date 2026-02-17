
using Domain.Interface;

using MediatR;

namespace Application.InteractionList
{
    public class ToggleFriendHandler:IRequestHandler<ToggleFriendCommand,string>
    {
        private readonly IInteractionListRepository _interactionListRepository;
        public ToggleFriendHandler(IInteractionListRepository interactionListRepository) 
        {
            _interactionListRepository = interactionListRepository;
        }
        public async Task<string> Handle(ToggleFriendCommand request,CancellationToken cancellationToken)
        {
            return await _interactionListRepository.ToggleFriend(request.list,cancellationToken);
        }
    }
}
