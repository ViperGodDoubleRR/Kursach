using MediatR;
using Contracts.DTO;

namespace Application.Users
{
    public class RegistrationUserCommand : IRequest<RegistrationUserResult>
    {
        public RegistrationUserDto User { get; }

        public RegistrationUserCommand(RegistrationUserDto user)
        {
            User = user;
        }
    }
}
