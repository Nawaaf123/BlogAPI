using System.Data;
using System.Data.SqlClient;
using Dapper;
using BlogAPI.Models;

namespace BlogAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new SqlConnection(_connectionString);

        public async Task<int> CreateUserAsync(User user)
        {
            using var conn = Connection;

            var parameters = new
            {
                user.Username,
                user.PasswordHash,
                user.Role,
                user.Email,
                user.IsActive
            };

            return await conn.ExecuteScalarAsync<int>(
                "usp_Users_Create",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            using var conn = Connection;

            return await conn.QueryFirstOrDefaultAsync<User>(
                "usp_Users_GetById",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            using var conn = Connection;

            return await conn.QueryAsync<User>(
                "usp_Users_GetAll",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            using var conn = Connection;

            var rows = await conn.ExecuteAsync(
                "usp_Users_Update",
                new
                {
                    user.Id,
                    user.Username,
                    user.Role,
                    user.Email,
                    user.IsActive
                },
                commandType: CommandType.StoredProcedure
            );

            return rows > 0;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            using var conn = Connection;

            var rows = await conn.ExecuteAsync(
                "usp_Users_Delete",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );

            return rows > 0;
        }

        public async Task<User?> GetUserByUsernameAndPasswordHashAsync(string username, string passwordHash)
        {
            using var conn = Connection;

            return await conn.QueryFirstOrDefaultAsync<User>(
                "usp_Users_GetByUsernameAndPasswordHash",
                new { Username = username, PasswordHash = passwordHash },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<bool> UpdatePasswordAsync(int id, string newPasswordHash)
        {
            using var conn = Connection;

            var rows = await conn.ExecuteAsync(
                "usp_Users_UpdatePassword",
                new { Id = id, PasswordHash = newPasswordHash },
                commandType: CommandType.StoredProcedure
            );

            return rows > 0;
        }
    }
}
