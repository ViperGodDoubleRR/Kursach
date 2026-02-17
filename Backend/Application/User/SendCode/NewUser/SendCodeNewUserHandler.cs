using Domain.Interface;

using MediatR;

using System;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using Domain.Services;
namespace Application.Users
{
    public class SendCodeNewUserHandler : IRequestHandler<SendCodeNewUserCommand, object>
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;

        public SendCodeNewUserHandler(IUserRepository userRepository, IEmailService emailService)
        {
            _userRepository = userRepository;
            _emailService = emailService;
        }

        public async Task<object> Handle(SendCodeNewUserCommand request, CancellationToken cancellationToken)
        {
            string email = request.Email;

            var userId = await _userRepository.GetIdToEmail(email, cancellationToken);

            if (userId > 0)
            {
                var user = await _userRepository.GetUserById(userId, cancellationToken);
                if (!string.IsNullOrWhiteSpace(user.Login) && !string.IsNullOrWhiteSpace(user.Password))
                {
                    return new { success = false, error = "Пользователь с таким email уже существует" };
                }
            }
            else
            {
                userId = await _userRepository.CreateUser(email, cancellationToken);
                if (userId <= 0)
                    return new { success = false, error = "Ошибка при создании пользователя" };
            }

            var code = new Random().Next(100000, 999999);
            var saveResult = await _userRepository.SaveCode(userId, code, cancellationToken);
            if (!saveResult)
                return new { success = false, error = "Ошибка сохранения кода" };

            var emailSent = await _emailService.SendCodeAsync(email, code.ToString());
            if (!emailSent)
                return new { success = false, error = "Ошибка отправки email" };

            return new { success = true };
        }


    }
}