using BlogAPI.Models;

namespace BlogAPI.Repositories
{
    public interface IUserRepository
    {
        Task<int> CreateUserAsync(User user);
        Task<User?> GetUserByIdAsync(int id);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<bool> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(int id);
        Task<User?> GetUserByUsernameAndPasswordHashAsync(string username, string passwordHash);
        Task<bool> UpdatePasswordAsync(int id, string newPasswordHash);
    }
}
