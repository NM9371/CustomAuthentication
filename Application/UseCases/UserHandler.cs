using CustomAuthentication.Application.DTOs;
using CustomAuthentication.Application.Interfaces;
using CustomAuthentication.Domain.Entities;

namespace CustomAuthentication.Application.UseCases
{
    public class UserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IHasher _hasher;
        private readonly ITokenHandler _tokenHandler;

        public UserHandler(
            IUserRepository userRepository,
            IHasher hasher,
            ITokenHandler tokenHandler)
        {
            _userRepository = userRepository;
            _hasher = hasher;
            _tokenHandler = tokenHandler;
        }
        public async Task CreateAsync(UserDTO userDTO)
        {
            var existing = await _userRepository.GetByLoginAsync(userDTO.Login);
            if (existing != null)
                throw new InvalidOperationException("User with this Login already exists");

            var passwordHash = _hasher.GenerateHash(userDTO.Password, out byte[] salt);
            var user = User.Create(userDTO.Login, passwordHash, salt);

            await _userRepository.AddAsync(user);
        }

        public async Task UpdateAsync(string token, UserDTO userDTO)
        {
            string? userID = _tokenHandler.VerifyToken(token);

            if (userID == null)
            {
                throw new InvalidOperationException("User not found");
            }

            var user = await _userRepository.GetByUserIDAsync(userID);

            if (user == null)
            {
                throw new InvalidOperationException("User not found");
            }
            user.Login = userDTO.Login;
            user.PasswordHash = _hasher.GenerateHash(userDTO.Password, out byte[] salt);
            user.HashSalt = salt;

            await _userRepository.ChangeCredentialsAsync(user);
        }
        public async Task DeleteAsync(string token)
        {
            string? userID = _tokenHandler.VerifyToken(token);

            if (userID == null)
            {
                throw new InvalidOperationException("UserID is not found");
            }

            User? user = await _userRepository.GetByUserIDAsync(userID);

            if (user == null)
            {
                throw new InvalidOperationException("User is not found");
            }

            await _userRepository.DeleteAsync(user);
        }
    }
}