using Application.Users;

using Contracts.DTO;

using Domain.Interface;

using MediatR;

namespace Application.User
{
    public class GetUserHandler : IRequestHandler<GetUserCommand, GetUser?>
    {
        private readonly IUserRepository _userRepository;

        public GetUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<GetUser?> Handle(GetUserCommand request,CancellationToken cancellationToken)
        {
            return await _userRepository.GetUser(request.Email,cancellationToken);
        }
    }

}