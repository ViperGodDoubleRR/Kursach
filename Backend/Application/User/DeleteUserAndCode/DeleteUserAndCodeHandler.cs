using Domain.Interface;

using MediatR;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using Domain.Services;
namespace Application.Users
{
    public class DeleteUserAndCodeHandler : IRequestHandler<DeleteUserAndCodeCommand,string>
    {
        private readonly IUserRepository _userRepository;

        public DeleteUserAndCodeHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<string> Handle(DeleteUserAndCodeCommand request, CancellationToken cancellationToken)
        {
            int id = await _userRepository.GetIdToEmail(request.Email);
            var responseid =await _userRepository.DeleteCode(id);
            var responseuser = await _userRepository.DeleteUser(id);
            if (responseid && responseuser)
                return "Пользователь и код удален";
            else
                return "Ошибка при удалении";
        }
    }
}