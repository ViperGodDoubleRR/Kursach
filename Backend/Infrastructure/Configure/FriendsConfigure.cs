using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Domain.Model;
namespace Infrastructure.Configure
{
    internal class FriendConfigure : IEntityTypeConfiguration<Friends>
    {
        public void Configure(EntityTypeBuilder<Friends> builder) {
            builder.HasKey(f => new { f.MyID, f.FriendID });
        }
    }
}
