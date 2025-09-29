using CustomAuthentication.Models;
using MongoDB.Driver;

namespace CustomAuthentication.Repositories
{
    public class MongoUserRepository : IUserRepository
    {
        private readonly IMongoCollection<User> _users;

        public MongoUserRepository(MongoDbContext ctx)
        {
            _users = ctx.Users;
        }

        public async Task CreateAsync(User user) =>
            await _users.InsertOneAsync(user);

        public async Task<User?> GetByLoginAsync(string login) =>
            await _users.Find(u => u.Login == login).FirstOrDefaultAsync();

        public async Task ChangeCredentialsAsync(User user) =>
            await _users.ReplaceOneAsync(u => u.Id == user.Id, user);

        public async Task DeleteAsync(User user) =>
            await _users.DeleteOneAsync(u => u.Id == user.Id);
    }
}
