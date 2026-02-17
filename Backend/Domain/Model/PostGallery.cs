using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Model
{
    public class PostGallery
    {
        [Key, Column(Order = 1)]
        public int PostID { get; set; }
        public Post? Post { get; set; }

        [Key, Column(Order = 2)]
        public string Photo { get; set; } = string.Empty;
    }

}
