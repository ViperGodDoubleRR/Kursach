using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Model
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserID { get; set; }

        public string? Login { get; set; } = string.Empty;
        public string? Password { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Email { get; set; } = string.Empty;
        public string? TagUser { get; set; } = string.Empty;
        public DateTime CreateTime { get; set; }
        public CodeReady? CodeReady { get; set; }
        public ICollection<BlackList> BlackList { get; set; } = new List<BlackList>();
        public ICollection<BlackList> BlackListOther { get; set; } = new List<BlackList>();

        public ICollection<Friends> Friends { get; set; } = new List<Friends>();

        public ICollection<Friends> FriendsOther { get; set; } = new List<Friends>();

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<SubComment> SubComments { get; set; } = new List<SubComment>();
        public ICollection<Post> Posts { get; set; } = new List<Post>();
        public ICollection<LikePost> LikePosts { get; set; } = new List<LikePost>();

        public ICollection<UserGallery> Gallery { get; set; } = new List<UserGallery>();
        public ICollection<ChatUser> ChatUsers { get; set; } = new List<ChatUser>();
        public ICollection<Message> SentMessages { get; set; } = new List<Message>();
    }

}
