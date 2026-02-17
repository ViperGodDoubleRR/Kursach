using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.DTO
{
    public class ExportChatsList
    {
        public List<ExportChat> List { get; set; }
        public class ExportChat
        {
            public string ChatName { get; set; } = string.Empty;
            public bool IsPublic {  get; set; }
            public bool IsDirect {  get; set; }
            public DateTime CreateTimeChat {  get; set; }
            public List<ExportMessage> List { get; set; }
        }
        public class ExportMessage
        {
            public string Text { get; set; } = string.Empty;
            public DateTime CreateTimeMessage { get; set; }
            public string NamePartner { get; set; } = string.Empty;
        }
    }
}
