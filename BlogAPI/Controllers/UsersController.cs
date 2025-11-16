using BlogAPI.Models;
using BlogAPI.Providers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]   // Only Admin can manage users
    public class UsersController : ControllerBase
    {
        private readonly IUserProvider _userProvider;

        public UsersController(IUserProvider userProvider)
        {
            _userProvider = userProvider;
        }

        // CREATE USER
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateRequest request)
        {
            var user = new User
            {
                Username = request.Username,
                PasswordHash = request.Password, // plain text, will hash inside provider
                Role = request.Role,
                Email = request.Email,
                IsActive = true
            };

            var newId = await _userProvider.CreateUserAsync(user);
            return Ok(new { UserId = newId, message = "User created successfully" });
        }

        // GET ALL USERS
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userProvider.GetAllUsersAsync();
            return Ok(users);
        }

        // GET USER BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userProvider.GetUserByIdAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }

        // UPDATE USER
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User user)
        {
            user.Id = id;
            var updated = await _userProvider.UpdateUserAsync(user);

            if (!updated)
                return NotFound();

            return Ok(new { message = "User updated successfully" });
        }

        // DELETE USER
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var deleted = await _userProvider.DeleteUserAsync(id);

            if (!deleted)
                return NotFound();

            return Ok(new { message = "User deleted successfully" });
        }
    }
}
