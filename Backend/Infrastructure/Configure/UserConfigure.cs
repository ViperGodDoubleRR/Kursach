using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Domain.Model;
namespace Infrastructure.Configure
{
    internal class UserConfigure : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.UserID);

            builder
                .HasOne(u => u.CodeReady)
                .WithOne(cr => cr.User)
                .HasForeignKey<CodeReady>(cr => cr.UserID)
                .OnDelete(DeleteBehavior.Cascade);
            builder
                .HasMany(u => u.BlackList)
                .WithOne(b => b.Me)
                .HasForeignKey(b => b.MyID)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .HasMany(u => u.BlackListOther)
                .WithOne(b => b.Friend)
                .HasForeignKey(b => b.FriendID)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .HasMany(u => u.Friends)
                .WithOne(f => f.Me)
                .HasForeignKey(f => f.MyID)
                .OnDelete(DeleteBehavior.Restrict);
            builder
               .HasMany(u => u.FriendsOther)
               .WithOne(f => f.Friend)
               .HasForeignKey(f => f.FriendID)
               .OnDelete(DeleteBehavior.Restrict);
            builder
              .HasMany(u => u.Comments)
              .WithOne(cm => cm.User)
              .HasForeignKey(cm => cm.UserID)
              .OnDelete(DeleteBehavior.Cascade);
            builder
              .HasMany(u => u.SubComments)
              .WithOne(scm => scm.User)
              .HasForeignKey(scm => scm.UserID)
              .OnDelete(DeleteBehavior.Restrict);
            builder
              .HasMany(u => u.Posts)
              .WithOne(p => p.User)
              .HasForeignKey(p => p.UserID)
              .OnDelete(DeleteBehavior.Restrict);
            builder
                .HasMany(u => u.LikePosts)
                .WithOne(lp => lp.User)
                .HasForeignKey(lp => lp.UserID)
                .OnDelete(DeleteBehavior.Restrict);
            builder
              .HasMany(u => u.Gallery)
              .WithOne(ug => ug.User)
              .HasForeignKey(ug => ug.UserID)
              .OnDelete(DeleteBehavior.Cascade);
            builder
                .HasMany(u => u.ChatUsers)
                .WithOne(chu => chu.User)
                .HasForeignKey(chu => chu.UserID)
                .OnDelete(DeleteBehavior.Restrict);
            builder
                .HasMany(u => u.SentMessages)
                .WithOne(m => m.Sender)
                .HasForeignKey(m => m.SenderID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
