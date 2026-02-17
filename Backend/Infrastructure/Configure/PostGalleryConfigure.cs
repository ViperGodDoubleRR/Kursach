using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Domain.Model;
namespace Infrastructure.Configure
{
    internal class PostGalleryConfigure : IEntityTypeConfiguration<PostGallery>
    {
        public void Configure(EntityTypeBuilder<PostGallery> builder)
        {
            builder.HasKey(ug => new { ug.PostID, ug.Photo });            
        }
    }
}
