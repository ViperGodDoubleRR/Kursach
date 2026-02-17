using MediatR;

namespace Application.Users
{
    public class DeleteUserAndCodeCommand : IRequest<string>
    {
        public string Email { get; set; } = string.Empty;
        public DeleteUserAndCodeCommand(string email)
        {
            Email = email;
        }
    }
}