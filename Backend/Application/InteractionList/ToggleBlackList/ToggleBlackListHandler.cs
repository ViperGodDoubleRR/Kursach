
using Domain.Interface;

using MediatR;

namespace Application.InteractionList
{
    public class ToggleBlackListHandler:IRequestHandler<ToggleBlackListCommand, string>
    {
        private readonly IInteractionListRepository _interactionListRepository;
        public ToggleBlackListHandler(IInteractionListRepository interactionListRepository) 
        {
            _interactionListRepository = interactionListRepository;
        }
        public async Task<string> Handle(ToggleBlackListCommand request,CancellationToken cancellationToken)
        {
            return await _interactionListRepository.ToggleBlackList(request.list,cancellationToken);
        }
    }
}
