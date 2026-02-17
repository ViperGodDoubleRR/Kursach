using System;
using System.Collections.Generic;
using System.Text;

using Domain.Interface;

using MediatR;

namespace Application.User
{
    public class GetUserEmailHandler:IRequestHandler<GetUserEmailCommand,string>              
    {
        private readonly IUserRepository _userRepository;
        public GetUserEmailHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<string> Handle(GetUserEmailCommand request, CancellationToken cancellation)
        {
            return await _userRepository.GetUserEmail(request.Id,cancellation);
        }
    }
}
