
using Contracts.DTO;

using MediatR;

namespace Application.InteractionList
{
    public class ToggleFriendCommand:IRequest<string>
    {
        public InteractionFriend list {  get; set; }
        public ToggleFriendCommand(InteractionFriend list) 
        {
            this.list = list;
        }
    }
}
