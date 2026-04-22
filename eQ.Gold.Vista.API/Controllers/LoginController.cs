using System;
using System.Threading.Tasks;
using eQ.Gold.Vista.API.Entities;
using eQ.Gold.Vista.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace eQ.Gold.Vista.API.Controllers
{
    public class LoginController : BaseApiController
    {
        private readonly ILoginService _loginService;
        private readonly ILogger<LoginController> _logger;

        public LoginController(ILoginService loginService, ILogger<LoginController> logger)
        {
            _loginService = loginService;
            _logger = logger;
        }

        [HttpPost("Login")]
        public async Task<ActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Login request cannot be null.", data = null });
                }

                if (string.IsNullOrWhiteSpace(request.Username))
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Username is required.", data = null });
                }

                if (string.IsNullOrWhiteSpace(request.Password))
                {
                    return BadRequest(new ApiResponse { status = "Error", message = "Password is required.", data = null });
                }

                var result = await _loginService.AuthenticateAsync(request);
                return Ok(new ApiResponse
                {
                    success = "true",
                    status = "Success",
                    message = "Login successful.",
                    data = result
                });
            }
            catch (ArgumentException ex) when (ex.Message.Contains("Invalid username or password", StringComparison.OrdinalIgnoreCase))
            {
                return Unauthorized(new ApiResponse { status = "Error", message = ex.Message, data = null });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while authenticating user");
                return StatusCode(500, new ApiResponse { status = "Error", message = "An error occurred while processing your request.", data = null });
            }
        }
    }
}
