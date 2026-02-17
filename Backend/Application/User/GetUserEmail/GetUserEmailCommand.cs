using System;
using System.Collections.Generic;
using System.Text;

using MediatR;

namespace Application.User
{
    public class GetUserEmailCommand:IRequest<string>
    {
        public int Id { get; set; }
        public GetUserEmailCommand(int id)
        { 
            this.Id = id; 
        }
    }
}
