using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Model
{
    public class LikePost
    {
        public int UserID { get; set; }
        public User? User { get; set; }

        public int PostID { get; set; }
        public Post? Post { get; set; }
    }

}
