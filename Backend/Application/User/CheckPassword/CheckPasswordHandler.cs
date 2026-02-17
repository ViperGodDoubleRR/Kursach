using Domain.Interface;

using MediatR;

using System.Threading;
using System.Threading.Tasks;

namespace Application.Users
{
    public class CheckPasswordHandler : IRequestHandler<CheckPasswordCommand, bool>
    {
        private readonly IUserRepository _userRepository;

        public CheckPasswordHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> Handle(CheckPasswordCommand request, CancellationToken cancellationToken)
        {
            var userId = await _userRepository.GetIdToEmail(request.Email, cancellationToken);

            if (userId == 0)
            {
                Console.WriteLine($"❌ Пользователь с email {request.Email} не найден");
                return false;
            }

            var isValid = await _userRepository.CheckPassword(userId, request.Password, cancellationToken);

            if (isValid)
            {
                Console.WriteLine($"✅ Пароль для пользователя {request.Email} верный");
            }
            else
            {
                Console.WriteLine($"❌ Пароль для пользователя {request.Email} неверный");
            }

            return isValid;
        }
    }
}