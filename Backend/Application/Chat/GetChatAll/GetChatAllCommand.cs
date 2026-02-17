
using MediatR;
using Contracts.DTO;

namespace Application.Chat
{
    public class GetChatAllCommand:IRequest<GetChatAll>
    {
        public int UserId {  get; set; }
        public GetChatAllCommand(int id)
        { 
            UserId = id; 
        }
    }
}
