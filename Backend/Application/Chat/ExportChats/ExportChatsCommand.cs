    using System;
    using System.Collections.Generic;
    using System.Text;

    using MediatR;
    using Contracts.DTO;
    namespace Application.Chat
    {
        public class ExportChatsCommand:IRequest<ExportChatsList>
        { 
            public int UserId { get; set; }
            public ExportChatsCommand(int id)
            {
                UserId = id;    
            }
        }
    }
