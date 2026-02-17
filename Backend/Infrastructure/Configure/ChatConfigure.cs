using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Domain.Model;
namespace Infrastructure.Configure
{
    internal class ChatConfigure : IEntityTypeConfiguration<Chat>
    {
        public void Configure(EntityTypeBuilder<Chat> builder) {
            builder.HasKey(ch => ch.ChatID);
            builder
                .HasMany(ch => ch.ChatUsers)
                .WithOne(chu => chu.Chat)
                .HasForeignKey(chu => chu.ChatID)
                .OnDelete(DeleteBehavior.Cascade);
            builder
                .HasMany(ch => ch.Messages)
                .WithOne(m => m.Chat)
                .HasForeignKey(m => m.ChatID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
