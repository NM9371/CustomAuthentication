using CustomAuthentication.Application.DTOs;
using CustomAuthentication.Application.Interfaces;

namespace CustomAuthentication.Application.UseCases;

public class AuthenticateUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IHasher _hasher;
    private readonly ITokenHandler _tokenHandler;

    public AuthenticateUserHandler(
        IUserRepository userRepository,
        IHasher hasher,
        ITokenHandler tokenHandler)
    {
        _userRepository = userRepository;
        _hasher = hasher;
        _tokenHandler = tokenHandler;
    }

    public async Task<string> Handle(UserDTO dto)
    {
        var user = await _userRepository.GetByLoginAsync(dto.Login);
        if (user == null || !_hasher.VerifyHash(dto.Password, user.HashSalt, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid login or password");

        return _tokenHandler.GenerateToken(user.Id, user.Login);
    }
}
