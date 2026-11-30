using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Data
{
    public class EcommerceDbContext:DbContext
    {
        public EcommerceDbContext(DbContextOptions options):base(options)
        {
        
        }
        public DbSet<Model.User> Users { get; set; }  
    }
}
