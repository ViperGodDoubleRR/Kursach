
using Domain.Interface;

using MediatR;

namespace Application.User
{
    public class ChangeEmailHandler : IRequestHandler<ChangeEmailCommand, bool>
    {
        private readonly IUserRepository _userRepository;
        public ChangeEmailHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<bool> Handle(ChangeEmailCommand request, CancellationToken cancellation)
        {
            var newid = await _userRepository.GetIdToEmail(request.Change.NewEmail);
            if (newid ==0)
                return false;
            var isvalid = await _userRepository.CheckCode(newid, request.Change.NewCode, cancellation);
            if (isvalid)
            {
                await _userRepository.DeleteCode(newid);
                await _userRepository.DeleteUser(newid);
                var oldid = await _userRepository.GetIdToEmail(request.Change.OldEmail);
                if (oldid == 0)
                    return false;
                return await _userRepository.ChangeEmail(oldid, request.Change.NewEmail, cancellation);
            }
            else 
                return false;
        }
    }
}
