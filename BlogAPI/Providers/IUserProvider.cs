using BlogAPI.Models;

namespace BlogAPI.Providers
{
    public interface IUserProvider
    {
        Task<int> CreateUserAsync(User user);
        Task<User?> GetUserByIdAsync(int id);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<bool> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(int id);
        Task<User?> LoginAsync(string username, string password);
        Task<bool> UpdatePasswordAsync(int id, string newPassword);
    }
}
