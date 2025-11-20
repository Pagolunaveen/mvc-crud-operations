using crud_with_mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace crud_with_mvc.context
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}
