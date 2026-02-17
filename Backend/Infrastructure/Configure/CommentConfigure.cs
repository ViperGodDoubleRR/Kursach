using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Domain.Model;
namespace Infrastructure.Configure
{
    internal class CommentConfigure : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder) {
            builder.HasKey(c => c.CommentID);
            builder
                .HasMany(cm => cm.SubComments)
                .WithOne(scm => scm.Comment)
                .HasForeignKey(scm => scm.CommentID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
