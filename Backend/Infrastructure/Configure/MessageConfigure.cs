using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Domain.Model;
namespace Infrastructure.Configure
{
    internal class MessageConfigure : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder) {
            builder.HasKey(m => m.MessageID);
            builder
                .HasMany(m => m.MessageGalleries)
                .WithOne(mg => mg.Message)
                .HasForeignKey(mg => mg.MessageID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
