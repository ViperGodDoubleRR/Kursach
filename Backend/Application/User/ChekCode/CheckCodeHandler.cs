using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Domain.Interface;

namespace Application.Users
{
    public class CheckCodeHandler : IRequestHandler<CheckCodeCommand, bool>
    {
        private readonly IUserRepository _userRepository;

        public CheckCodeHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> Handle(CheckCodeCommand request, CancellationToken cancellationToken)
        {
            var userId = await _userRepository.GetIdToEmail(request.Email, cancellationToken);

            if (userId == 0)
            {
                Console.WriteLine($"❌ Пользователь с email {request.Email} не найден");
                return false;
            }

            var isValid = await _userRepository.CheckCode(userId, request.Code, cancellationToken);

            if (isValid)
            {
                Console.WriteLine($"✅ Код {request.Code} для пользователя {request.Email} верный");
                await _userRepository.DeleteCode(userId, cancellationToken);
            }
            else
            {
                Console.WriteLine($"❌ Код {request.Code} для пользователя {request.Email} неверный");
            }

            return isValid;
        }
    }
}