using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Model
{
    public class ChatUser
    {
        [Key, Column(Order = 1)]
        public int ChatID { get; set; }
        public Chat? Chat { get; set; }

        [Key, Column(Order = 2)]
        public int UserID { get; set; }
        public User? User { get; set; }

        public bool IsAdmin { get; set; }
    }
}
