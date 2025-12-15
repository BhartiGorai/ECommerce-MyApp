using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce_MyApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_MyApp.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Users> Users { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    modelBuilder.HasDefaultSchema("APPS");
        //    modelBuilder.Entity<Users>(entity =>
        //    {
        //        entity.ToTable("USERS");
        //        entity.HasKey(e => e.ID);

        //        entity.Property(e => e.USERNAME)
        //              .HasColumnName("USERNAME")
        //              .IsRequired();

        //        entity.Property(e => e.EMAIL)
        //              .HasColumnName("EMAIL")
        //              .IsRequired();

        //        entity.Property(e => e.PASSWORD)
        //              .HasColumnName("PASSWORD")
        //              .IsRequired();

        //        entity.Property(e => e.ROLE)
        //              .HasColumnName("ROLE");

        //        entity.Property(e => e.ISVERIFIED)
        //              .HasColumnName("ISVERIFIED");
        //    });
        //}
    }
}
