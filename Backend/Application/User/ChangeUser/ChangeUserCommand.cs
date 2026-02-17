using System;
using System.Collections.Generic;
using System.Text;

using Contracts.DTO;

using MediatR;

namespace Application.User
{
    public class ChangeUserCommand:IRequest<bool>
    {
        public UpdateUser user;
        public ChangeUserCommand(UpdateUser user)
        {
            this.user=user;
        }
    }
}
