using System.ComponentModel.DataAnnotations;

namespace Domain.Model
{
    public class CodeReady
    {
        [Key]
        public int UserID { get; set; }
        public User? User { get; set; }

        public int Code { get; set; }
        public DateTime CreateTime { get; set; }
    }

}

