using api.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace api.Database
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<TestTable> TestTables { get; set; }
        //public DbSet<User> Users { get; set; }
        //public DbSet<Product> Products { get; set; }
    }
}
