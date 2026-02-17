using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Model
{
    public class SubComment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SubCommentID { get; set; }

        public int UserID { get; set; }
        public User? User { get; set; }

        public int CommentID { get; set; }
        public Comment? Comment { get; set; }

        public string Text { get; set; } = string.Empty;

        public DateTime CreateTime { get; set; }
    }

}
