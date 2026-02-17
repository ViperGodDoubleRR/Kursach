using MediatR;

namespace Application.Users
{
    public class SendCodeCommand : IRequest<object>
    {
        public string Email { get; set; } = string.Empty;

        public SendCodeCommand(string email)
        {
            Email = email;
        }
    }
}