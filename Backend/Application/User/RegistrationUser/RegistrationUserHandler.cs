using MediatR;
using Domain.Interface;

namespace Application.Users
{
    public class RegistrationUserHandler: IRequestHandler<RegistrationUserCommand, RegistrationUserResult>
    {
        private readonly IUserRepository _userRepository;

        public RegistrationUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<RegistrationUserResult> Handle(RegistrationUserCommand request,CancellationToken cancellationToken)
        {
            return await _userRepository.RegistrationUser(
                request.User,
                cancellationToken
            );
        }
    }
}
