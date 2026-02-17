using MediatR;
namespace Application.Message
{

    public class DeleteMessageCommand : IRequest<bool>
    {
        public int MessageId { get; set; }
        public DeleteMessageCommand(int id)
        {
            MessageId = id;
        }
    }
}
