
using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.DTO
{
    public class CreateChatDirect
    {
        public string Name { get; set; }
        public List<int> Id {  get; set; }= new List<int>();
    }
}
