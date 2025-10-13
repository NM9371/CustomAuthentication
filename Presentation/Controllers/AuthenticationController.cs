using CustomAuthentication.Application.DTOs;
using CustomAuthentication.Application.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace CustomAuthentication.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly AuthenticateUserHandler _authenticateUserHandler;
        private readonly UserHandler _userHandler;
        private readonly KafkaProducer _kafkaProducer;

        public AuthenticationController(
            AuthenticateUserHandler authenticateUserHandler,
            UserHandler userHandler,
            KafkaProducer kafkaProducer)
        {
            _authenticateUserHandler = authenticateUserHandler;
            _userHandler = userHandler;
            _kafkaProducer = kafkaProducer;
        }

        [HttpPost("CreateUser")]
        public async Task<ActionResult> CreateUser(UserDTO userDTO)
        {
            try
            {
                await _userHandler.CreateAsync(userDTO);
                return Ok();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("ValidateCredentials")]
        public async Task<ActionResult> ValidateCredentials(UserDTO userDTO)
        {
            try
            {
                var token = await _authenticateUserHandler.Handle(userDTO);
                await _kafkaProducer.PublishAsync($"User log in: {userDTO.Login}");
                return Ok(token);
            }
            catch (UnauthorizedAccessException ex)
            {
                await _kafkaProducer.PublishAsync($"User failed trying to log in: {userDTO.Login}");
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPut("UpdateCredentials")]
        public async Task<ActionResult> UpdateCredentials(UserDTO userDTO)
        {
            string authorizationToken = Request.Headers.Authorization.ToString();
            if (authorizationToken == null)
                return Unauthorized();

            try
            {
                await _userHandler.UpdateAsync(authorizationToken, userDTO);
                return Ok();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpDelete("DeleteUser")]
        public async Task<ActionResult> DeleteUser(string userLogin)
        {
            string authorizationToken = Request.Headers.Authorization.ToString();
            if (authorizationToken == null)
                return Unauthorized();

            try
            {
                await _userHandler.DeleteAsync(authorizationToken);
                return Ok();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}