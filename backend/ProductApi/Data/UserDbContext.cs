using Microsoft.EntityFrameworkCore;
using ProductApi.Models;

namespace ProductApi.Data
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
        {
        }

        public DbSet<USER> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<USER>(entity =>
            {
                entity.ToTable("User");
                entity.HasKey(u => u.UserId);
                // 💡 สั่งบังคับให้ EF Core รู้ว่าเป็น Identity Column จากระดับฐานข้อมูล
                entity.Property(u => u.UserId).ValueGeneratedOnAdd();
            });
        }
    }
}