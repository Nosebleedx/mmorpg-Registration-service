using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MmorpgAuthBackend.Models;

namespace MmorpgAuth.Data
{
    public class AppDbContext : DbContext
    {
        protected readonly IConfiguration Configuration;

        public AppDbContext(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(Configuration.GetConnectionString("DbConnectionString"));

        }
        public DbSet<User> users { get; set; }

    }
}
