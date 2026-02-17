using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Model
{
    public class Message
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MessageID { get; set; }

        public string Text { get; set; } = string.Empty;
        public DateTime CreateTime { get; set; }

        public int ChatID { get; set; }
        public Chat? Chat { get; set; }

        public int SenderID { get; set; }
        public User? Sender { get; set; }

        public ICollection<MessageGallery> MessageGalleries { get; set; } = new List<MessageGallery>();
    }
}
