using System;
using System.Collections.Generic;
using System.Text;

using Domain.Model;

using Infrastructure.Configure;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class DbContextPGAEK:DbContext
    {
        public DbContextPGAEK(DbContextOptions<DbContextPGAEK> option):base(option)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<ChatUser> ChatUsers { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Chat>Chats { get; set; }   
        public DbSet<MessageGallery> MessagesGallery { get; set; }
        public DbSet<CodeReady> CodeReady { get; set; }
        public DbSet<BlackList> BlackList { get; set; } 
        public DbSet<Friends> Friends { get; set; }
        public DbSet<SubComment> SubComments { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<LikePost> LikePosts { get; set; }
        public DbSet<PostGallery> PostGallery { get; set; }
        public DbSet<UserGallery> UserGallery { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new BlackListConfigure());
            modelBuilder.ApplyConfiguration(new ChatConfigure());
            modelBuilder.ApplyConfiguration(new ChatUserConfigure());
            modelBuilder.ApplyConfiguration(new CommentConfigure());
            modelBuilder.ApplyConfiguration(new LikePostConfigure());
            modelBuilder.ApplyConfiguration(new MessageConfigure());
            modelBuilder.ApplyConfiguration(new MessageGalleryConfigure());
            modelBuilder.ApplyConfiguration(new PostConfigure());
            modelBuilder.ApplyConfiguration(new PostGalleryConfigure());
            modelBuilder.ApplyConfiguration(new UserConfigure());
            modelBuilder.ApplyConfiguration(new UserGalleryConfigure());
            modelBuilder.ApplyConfiguration(new FriendConfigure());

        }

    }
}
