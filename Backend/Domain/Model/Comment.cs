using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Model
{
    public class Comment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CommentID { get; set; }

        public int UserID { get; set; }
        public User? User { get; set; }

        public string Text { get; set; } = string.Empty;

        public int PostID { get; set; }
        public Post? Post { get; set; }

        public DateTime CreateTime { get; set; }

        public ICollection<SubComment> SubComments { get; set; } = new List<SubComment>();
    }

}

