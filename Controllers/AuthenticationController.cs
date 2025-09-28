using CustomAuthentication.Models;
using CustomAuthentication.Repositories;
using CustomAuthentication.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomAuthentication.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthenticationController : ControllerBase
    {

        private readonly ILogger<AuthenticationController> _logger;
        private readonly IHasher _hasher;
        private readonly ITokenHandler _tokenWorker;
        private readonly IKey _key;
        private readonly IUserRepository _userRepository;

        public AuthenticationController(ILogger<AuthenticationController> logger, IHasher hasher, ITokenHandler tokenWorker, IKey key, IUserRepository userRepository)
        {
            _hasher = hasher;
            _logger = logger;
            _tokenWorker = tokenWorker;
            _key = key;
            _userRepository = userRepository;
        }

        [HttpPost("CreateUser")]
        public async Task<ActionResult> CreateUser(UserDTO userDTO)
        {
            if (userDTO == null)
            {
                return BadRequest();
            }

            User? user = await _userRepository.GetByLoginAsync(userDTO.Login);

            if (user != null)
            {
                return BadRequest("User with this login already exist");
            }

            await _userRepository.CreateAsync(new User
                {
                    Login = userDTO.Login,
                    Password = userDTO.Password,
                    PasswordHash = _hasher.GenerateHash(userDTO.Password, out byte[] salt),
                    HashSalt = salt
                }
            );
            return Ok();
        }

        [HttpPost("ValidateCredentials")]
        public async Task<ActionResult> ValidateCredentials(UserDTO userDTO)
        {
            if (userDTO == null)
            {
                return BadRequest();
            }

            User? user = await _userRepository.GetByLoginAsync(userDTO.Login);

            if (user == null)
            {
                return NotFound("User with this login is not found");
            }

            if (!_hasher.VerifyHash(userDTO.Password, user.HashSalt, user.PasswordHash))
            {
                return BadRequest("Wrong password");
            }

            var token = _tokenWorker.GenerateToken();

            return Ok(token);
        }


        [HttpPut("UpdateCredentials")]
        public async Task<ActionResult<User>> UpdateCredentials(UserPasswordUpdateModel userChanges)
        {
            if (userChanges == null)
            {
                return BadRequest();
            }

            Console.Write(Request.Headers.Authorization);
            string? tokenVerifyResult = _tokenWorker.VerifyToken(Request.Headers.Authorization);
            if (tokenVerifyResult != null) return BadRequest(tokenVerifyResult);

            User? user = await _userRepository.GetByLoginAsync(userChanges.OldLogin);

            if (user == null)
            {
                return NotFound();
            }

            user.Login = userChanges.Login;
            user.Password = userChanges.Password;
            user.PasswordHash = _hasher.GenerateHash(user.Password, out byte[] salt);
            user.HashSalt = salt;

            await _userRepository.ChangeCredentialsAsync(user);
            return Ok();
        }

        [HttpDelete("DeleteUser")]
        public async Task<ActionResult<User>> DeleteUser(string userLogin)
        {
            string? tokenVerifyResult = _tokenWorker.VerifyToken(Request.Headers.Authorization);
            if (tokenVerifyResult != null) return BadRequest(tokenVerifyResult);

            User? user = await _userRepository.GetByLoginAsync(userLogin);
            if (user == null)
            {
                return NotFound();
            }

            await _userRepository.DeleteAsync(user);
            return Ok();
        }
    }
}