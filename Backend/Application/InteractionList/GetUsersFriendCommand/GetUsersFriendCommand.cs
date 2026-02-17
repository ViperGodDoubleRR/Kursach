
using Contracts.DTO;
using MediatR;

namespace Application.InteractionList
{
    public class GetUsersFriendCommand:IRequest<GetUserInteractionList>
    {
        public int MyId {  get; set; }
        public GetUsersFriendCommand(int id)
        {
            MyId = id; 
        }
    }
}
