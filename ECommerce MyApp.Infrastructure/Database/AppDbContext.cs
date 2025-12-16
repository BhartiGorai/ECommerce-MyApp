using ECommerce_MyApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_MyApp.Infrastructure.Database
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Users> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Users>(entity =>
            {
                entity.HasKey(e => e.ID);

                entity.Property(e => e.ID);
            });
        }

    }
}
