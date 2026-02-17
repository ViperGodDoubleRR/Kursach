
using Contracts.DTO;

using MediatR;

namespace Application.InteractionList
{
    public class ToggleBlackListCommand:IRequest<string>
    {
        public InteractionFriend list {  get; set; }
        public ToggleBlackListCommand(InteractionFriend list) 
        {
            this.list = list;
        }
    }
}
