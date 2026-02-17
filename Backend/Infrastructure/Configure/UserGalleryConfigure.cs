using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Domain.Model;
namespace Infrastructure.Configure
{
    internal class UserGalleryConfigure : IEntityTypeConfiguration<UserGallery>
    {
        public void Configure(EntityTypeBuilder<UserGallery> builder)
        {
            builder.HasKey(ug => new { ug.UserID, ug.Photo });            
        }
    }
}
