using CustomAuthentication.Models;

namespace CustomAuthentication.Repositories
{
    public interface IUserRepository
    {
        Task CreateAsync(User user);
        Task<User?> GetByLoginAsync(string login);
        Task ChangeCredentialsAsync(User user);
        Task DeleteAsync(User user);
    }
}