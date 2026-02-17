using MediatR;

namespace Application.Users
{
    public class CheckPasswordCommand : IRequest<bool>
    {
        public string Email { get; }
        public string Password { get; }

        public CheckPasswordCommand(string email, string password)
        {
            Email = email;
            Password = password;
        }
    }
}