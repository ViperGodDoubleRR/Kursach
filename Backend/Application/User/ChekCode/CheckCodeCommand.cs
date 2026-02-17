using MediatR;

namespace Application.Users
{
    public class CheckCodeCommand : IRequest<bool>
    {
        public string Email { get; }
        public int Code { get; } 

        public CheckCodeCommand(string email, int code)
        {
            Email = email;
            Code = code;
        }
    }
}