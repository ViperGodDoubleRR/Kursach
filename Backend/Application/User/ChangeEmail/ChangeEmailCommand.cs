using System;
using System.Collections.Generic;
using System.Text;

using Contracts.DTO;

using MediatR;

namespace Application.User
{
    public class ChangeEmailCommand:IRequest<bool>
    {
        public ChangeEmail Change ;
        public ChangeEmailCommand(ChangeEmail change)
        {
           Change = change;
        }
    }
}
