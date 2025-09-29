using Microsoft.EntityFrameworkCore;
using CustomAuthentication.Models;

namespace CustomAuthentication.Services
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