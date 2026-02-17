
using Domain.Interface;

using MediatR;

namespace Application.User
{
    public class ChangeUserHandler:IRequestHandler<ChangeUserCommand,bool>
    {
        private readonly IUserRepository _userRepository;
        public ChangeUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<bool> Handle(ChangeUserCommand request, CancellationToken cancellation)
        {
           return await _userRepository.ChangeUser(request.user, cancellation);
        }
    }
}
