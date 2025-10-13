namespace CustomAuthentication.Application.Interfaces
{
    public interface ITokenHandler
    {
        string GenerateToken(string? userID, string login);
        string? VerifyToken(string token);

    }
}