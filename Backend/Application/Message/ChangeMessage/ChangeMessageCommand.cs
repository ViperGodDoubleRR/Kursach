using System;
using System.Collections.Generic;
using System.Text;
using Contracts.DTO;
using MediatR;

namespace Application.Message
{
    
    public class ChangeMessageCommand:IRequest<bool>
    {
        public ChangeMessage Message { get; set; }
        public ChangeMessageCommand(ChangeMessage message) { 
            Message = message;
        }
    }
}
