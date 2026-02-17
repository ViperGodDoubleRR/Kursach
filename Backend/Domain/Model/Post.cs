using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Model
{
    public class Post
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PostID { get; set; }

        public int UserID { get; set; }
        public User? User { get; set; }

        public string Text { get; set; } = string.Empty;

        public DateTime CreateTime { get; set; }
        public ICollection<LikePost> LikePosts { get; set; } = new List<LikePost>();
        public ICollection<PostGallery> PostsGallery { get; set; } = new List<PostGallery>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }

}
