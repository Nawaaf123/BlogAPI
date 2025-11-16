using BlogAPI.Models;
using BlogAPI.Repositories;

namespace BlogAPI.Providers
{
    public class UserProvider : IUserProvider
    {
        private readonly IUserRepository _userRepository;

        public UserProvider(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<int> CreateUserAsync(User user)
        {
            // Do NOT hash passwords (plain text)
            return await _userRepository.CreateUserAsync(user);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _userRepository.GetUserByIdAsync(id);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllUsersAsync();
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            return await _userRepository.UpdateUserAsync(user);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            return await _userRepository.DeleteUserAsync(id);
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            // Pass plain password to SQL
            return await _userRepository.GetUserByUsernameAndPasswordHashAsync(username, password);
        }

        public async Task<bool> UpdatePasswordAsync(int id, string newPassword)
        {
            // Store plain password
            return await _userRepository.UpdatePasswordAsync(id, newPassword);
        }
    }
}
