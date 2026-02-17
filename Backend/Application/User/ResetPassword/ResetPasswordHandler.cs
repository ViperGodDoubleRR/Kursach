using Domain.Interface;

using MediatR;

using System.Threading;
using System.Threading.Tasks;

namespace Application.Users
{
    public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, bool>
    {
        private readonly IUserRepository _userRepository;

        public ResetPasswordHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var id = await _userRepository.GetIdToEmail(request.Email, cancellationToken);

            if (id == 0)
            {
                return false;
            }
            var success = await _userRepository.ResetPassword(id, request.Password, cancellationToken);

            if (success)
                return true;
            else
                return false;
        }
    }
}