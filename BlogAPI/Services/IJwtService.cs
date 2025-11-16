using BlogAPI.Models;

namespace BlogAPI.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
