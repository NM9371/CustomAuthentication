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

        [HttpPost("Create")]
        public async Task<ActionResult> Create(UserDTO user)
        {
            if (user == null)
            {
                return BadRequest();
            }

            User? authorizeUserAs = await _userRepository.GetByLoginAsync(user.Login);

            if (authorizeUserAs != null)
            {
                return BadRequest("User with this login already exist");
            }

            await _userRepository.CreateAsync(new User
                {
                    Login = user.Login,
                    Password = user.Password,
                    PasswordHash = _hasher.GenerateHash(user.Password, out byte[] salt),
                    HashSalt = salt
                }
            );
            return Ok();
        }

        [HttpPost("Read")]
        public async Task<ActionResult> Read(UserDTO user)
        {
            if (user == null)
            {
                return BadRequest();
            }

            User? authorizeUserAs = await _userRepository.GetByLoginAsync(user.Login);

            if (authorizeUserAs == null)
            {
                return NotFound("User with this login is not found");
            }

            if (!_hasher.VerifyHash(user.Password, authorizeUserAs.HashSalt, authorizeUserAs.PasswordHash))
            {
                return BadRequest("Wrong password");
            }

            var token = _tokenWorker.GenerateToken();

            return Ok(token);
        }


        [HttpPut("Update")]
        public async Task<ActionResult<User>> Update(UserPasswordUpdateModel userChanges)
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

        [HttpDelete("Delete")]
        public async Task<ActionResult<User>> Delete(string userLogin)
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