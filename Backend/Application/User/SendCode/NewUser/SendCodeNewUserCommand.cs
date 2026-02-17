using MediatR;

namespace Application.Users
{
    public class SendCodeNewUserCommand : IRequest<object>
    {
        public string Email { get; set; } = string.Empty;

        public SendCodeNewUserCommand(string email)
        {
            Email = email;
        }
    }
}