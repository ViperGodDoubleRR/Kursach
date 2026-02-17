using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Model
{
    public class BlackList
    {
        public int MyID { get; set; }
        public User? Me { get; set; }

        public int FriendID { get; set; }
        public User? Friend { get; set; }
    }
}
