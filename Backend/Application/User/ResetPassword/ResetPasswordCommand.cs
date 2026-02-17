using MediatR;

namespace Application.Users
{
    public class ResetPasswordCommand : IRequest<bool>
    {
        public string Email { get; }
        public string Password { get; }

        public ResetPasswordCommand(string email, string password)
        {
            Email = email;
            Password = password;
        }
    }

}