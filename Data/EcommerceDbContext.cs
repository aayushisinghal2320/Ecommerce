using Ecommerce.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace Ecommerce.Data
{
    public class EcommerceDbContext:DbContext
    {
        public EcommerceDbContext(DbContextOptions options):base(options)
        {
        
        }
        public DbSet<Model.User> Users { get; set; }  
        public DbSet<Model.Role> Roles { get; set; }
        public DbSet<Model.UserRole> UserRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<UserRole>().HasKey(ur => new { ur.RoleId, ur.UserId });
            modelBuilder.Entity<UserRole>().HasOne(my => my.User).WithMany(ur => ur.UserRoles).HasForeignKey(my=>my.UserId);
            modelBuilder.Entity<UserRole>().HasOne(my => my.Role).WithMany(ur => ur.UserRoles).HasForeignKey(my=>my.RoleId);
        }
    }
}
