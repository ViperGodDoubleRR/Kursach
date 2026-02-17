using System;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<DbContextPGAEK>
    {
        public DbContextPGAEK CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DbContextPGAEK>();
            optionsBuilder.UseSqlServer("Server=DESKTOP-D1TMPB4\\SQLEXPRESS;Database=PgaekDb;Trusted_Connection=True;TrustServerCertificate=True;");
            return new DbContextPGAEK(optionsBuilder.Options);
        }
    }
}
