using Domain.Interface;

using MediatR;

using System;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using Domain.Services;
namespace Application.Users
{
    public class SendCodeHandler : IRequestHandler<SendCodeCommand, object>
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;

        public SendCodeHandler(IUserRepository userRepository, IEmailService emailService)
        {
            _userRepository = userRepository;
            _emailService = emailService;
        }

        public async Task<object> Handle(SendCodeCommand request, CancellationToken cancellationToken)
        {
            string email = request.Email;

            var userId = await _userRepository.GetIdToEmail(email, cancellationToken);
            if (userId>0)
            {
                var random = new Random();
                var code = random.Next(100000, 999999).ToString();

                var saveResult = await _userRepository.SaveCode(userId, int.Parse(code), cancellationToken);
                if (!saveResult)
                    return "Ошибка сохранения кода";

                var emailSent = await _emailService.SendCodeAsync(email, code);

                return emailSent;

            }
            return "Ошибка при отправке кода";
        }
    }
}