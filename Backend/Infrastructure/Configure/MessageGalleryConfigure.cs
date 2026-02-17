using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Domain.Model;
namespace Infrastructure.Configure
{
    internal class MessageGalleryConfigure : IEntityTypeConfiguration<MessageGallery>
    {
        public void Configure(EntityTypeBuilder<MessageGallery> builder)
        {
            builder.HasKey(ug => new { ug.MessageID, ug.Photo });            
        }
    }
}
