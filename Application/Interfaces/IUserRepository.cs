using CustomAuthentication.Domain.Entities;

namespace CustomAuthentication.Application.Interfaces
{
    public interface IUserRepository
    {
        Task AddAsync(User user);
        Task<User?> GetByUserIDAsync(string userID);
        Task<User?> GetByLoginAsync(string login);
        Task ChangeCredentialsAsync(User user);
        Task DeleteAsync(User user);
    }
}