using CustomAuthentication.Application.Interfaces;
using CustomAuthentication.Domain.Entities;
using CustomAuthentication.Infrastructure.Persistence.PostgreSQL.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CustomAuthentication.Infrastructure.Persistence.PostgreSQL.Repositories
{
    public class PostgresUserRepository : IUserRepository
    {
        private readonly PosrgresDbContext _db;

        public PostgresUserRepository()
        {
            _db = new PosrgresDbContext();
        }
        public async Task AddAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();

        }
        public async Task<User?> GetByLoginAsync(string login)
        {
            return await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Login == login);
        }

        public async Task<User?> GetByUserIDAsync(string userId)
        {
            return await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId);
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
