    using System;
    using System.Collections.Generic;
    using System.Text;
    using Contracts.DTO;
    using MediatR;

    namespace Application.Message
    {
    
        public class ClearMessageCommand:IRequest<bool>
        {
           public int ChatId {  get; set; }
            public ClearMessageCommand(int  id) { 
                ChatId = id;
            }
        }
    }
