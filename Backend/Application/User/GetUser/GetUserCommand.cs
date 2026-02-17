using System;
using System.Collections.Generic;
using System.Text;
using Contracts.DTO;
using MediatR;

namespace Application.User
{
    public class GetUserCommand : IRequest<GetUser?>
    {
        public string Email { get; }

        public GetUserCommand(string email)
        {
            Email = email;
        }
    }

}
