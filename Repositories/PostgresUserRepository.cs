using CustomAuthentication.Models;
using CustomAuthentication.Services;
using Microsoft.EntityFrameworkCore;

namespace CustomAuthentication.Repositories
{
    public class PostgresUserRepository : IUserRepository
    {
        private readonly PosrgresDbContext _db;

        public PostgresUserRepository()
        {
            _db = new PosrgresDbContext();
        }
        public async Task CreateAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();

        }
        public async Task<User?> GetByLoginAsync(string login)
        {
            return await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Login == login);
        }

        public async Task ChangeCredentialsAsync(User user)
        {
            _db.Update(user);
            await _db.SaveChangesAsync();
            return;
        }

        public async Task DeleteAsync(User user)
        {
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return;
        }
    }
}
