using Microsoft.EntityFrameworkCore;
using CustomAuthentication.Domain.Entities;

namespace CustomAuthentication.Infrastructure.Persistence.PostgreSQL.Contexts
{
    public class PosrgresDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public PosrgresDbContext()
        {
            Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=authDB;Port=5432;Database=postgres;Username=postgres;Password=Master1234");
        }
    }
}