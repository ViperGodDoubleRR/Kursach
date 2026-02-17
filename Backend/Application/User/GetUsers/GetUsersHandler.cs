using System;
using System.Collections.Generic;
using System.Text;

using Contracts.DTO;

using Domain.Interface;

using MediatR;

namespace Application.User
{
    public class GetUsersHandler:IRequestHandler<GetUsersCommand, List<GetUser>>
    {
        private readonly IUserRepository _userRepository;
        public GetUsersHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<List<GetUser>> Handle(GetUsersCommand request, CancellationToken cancellationToken)
        {
            return await _userRepository.GetUsersAll(cancellationToken);
        }
    }
}
