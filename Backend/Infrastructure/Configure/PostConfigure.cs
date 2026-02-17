using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Model;
namespace Infrastructure.Configure
{
    internal class PostConfigure : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder) {
            builder.HasKey(p => p.PostID);
            builder
                .HasMany(p => p.LikePosts)
                .WithOne(lk => lk.Post)
                .HasForeignKey(lk => lk.PostID)
                .OnDelete(DeleteBehavior.Cascade);
            builder
                .HasMany(p=>p.PostsGallery)
                .WithOne(pg => pg.Post)
                .HasForeignKey(pg =>pg.PostID)
                .OnDelete(DeleteBehavior.Cascade);
            builder
                .HasMany(p => p.Comments)
                .WithOne(cm => cm.Post)
                .HasForeignKey(cm => cm.PostID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
