    using System;
    using System.Collections.Generic;
    using System.Text;
    using Contracts.DTO;
    using MediatR;

    namespace Application.Message
    {
    
        public class CreateMessageCommand:IRequest<bool>
        {
           public CreateMessage Message { get; set; }
            public CreateMessageCommand(CreateMessage message) { 
                Message = message;
            }
        }
    }
