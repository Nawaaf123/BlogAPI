using BlogAPI.Models;
using BlogAPI.Providers;
using BlogAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlogAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserProvider _userProvider;
        private readonly IJwtService _jwtService;

        public AuthController(IUserProvider userProvider, IJwtService jwtService)
        {
            _userProvider = userProvider;
            _jwtService = jwtService;
        }

        public class LoginRequest
        {
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _userProvider.LoginAsync(request.Username, request.Password);

            if (user == null)
                return Unauthorized(new { message = "Invalid username or password" });

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                token,
                id = user.Id,
                username = user.Username,
                role = user.Role
            });
        }
    }
}
