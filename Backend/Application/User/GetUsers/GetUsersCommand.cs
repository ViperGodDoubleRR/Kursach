using System;
using System.Collections.Generic;
using System.Text;

using Contracts.DTO;

using MediatR;

namespace Application.User
{
    public class GetUsersCommand : IRequest<List<GetUser>>
    {
    }
}
