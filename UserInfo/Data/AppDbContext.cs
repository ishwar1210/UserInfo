using System;
using Microsoft.EntityFrameworkCore;
using UserInfo.Models;

namespace UserInfo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(b =>
            {
                b.HasKey(u => u.Id);
                b.Property(u => u.UserName).IsRequired();
                b.Property(u => u.Email).IsRequired();
                b.Property(u => u.Password).IsRequired();
                b.Property(u => u.DOB).HasConversion(
                    d => d.ToDateTime(new TimeOnly(0, 0)),
                    dt => DateOnly.FromDateTime(dt)
                );
            });
        }
    }
}