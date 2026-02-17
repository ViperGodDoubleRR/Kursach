using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Model
{
    public class MessageGallery
    {
        [Key, Column(Order = 1)]
        public int MessageID { get; set; }
        public Message? Message { get; set; }

        [Key, Column(Order = 2)]
        public string Photo { get; set; } = string.Empty;
    }

}
