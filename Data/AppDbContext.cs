using Microsoft.EntityFrameworkCore;
using HybridAspNetApp.Models;

namespace HybridAspNetApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}
