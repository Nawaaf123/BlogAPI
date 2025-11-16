using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using BlogAPI.Models;

namespace BlogAPI.Repositories
{
    public class BlogRepository : IBlogRepository
    {
        private readonly string _connectionString;

        public BlogRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // This gives us a fresh SQL connection each time
        private IDbConnection Connection => new SqlConnection(_connectionString);

        // CREATE BLOG
        public async Task<int> CreateBlogAsync(Blog blog)
        {
            using var conn = Connection;

            var newId = await conn.ExecuteScalarAsync<int>(
                "usp_Blogs_Create",
                new
                {
                    blog.Title,
                    blog.Content,
                    blog.AuthorId,
                    blog.IsPublished
                },
                commandType: CommandType.StoredProcedure
            );

            return newId;
        }

        // GET BLOG BY ID
        public async Task<Blog?> GetBlogByIdAsync(int id)
        {
            using var conn = Connection;

            return await conn.QueryFirstOrDefaultAsync<Blog>(
                "usp_Blogs_GetById",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );
        }

        // GET ALL BLOGS
        public async Task<IEnumerable<Blog>> GetAllBlogsAsync()
        {
            using var conn = Connection;

            return await conn.QueryAsync<Blog>(
                "usp_Blogs_GetAll",
                commandType: CommandType.StoredProcedure
            );
        }

        // UPDATE BLOG
        public async Task<bool> UpdateBlogAsync(Blog blog)
        {
            using var conn = Connection;

            var rows = await conn.ExecuteAsync(
                "usp_Blogs_Update",
                new
                {
                    blog.Id,
                    blog.Title,
                    blog.Content,
                    blog.IsPublished
                },
                commandType: CommandType.StoredProcedure
            );

            return rows > 0;
        }

        // DELETE BLOG
        public async Task<bool> DeleteBlogAsync(int id)
        {
            using var conn = Connection;

            var rows = await conn.ExecuteAsync(
                "usp_Blogs_Delete",
                new { Id = id },
                commandType: CommandType.StoredProcedure
            );

            return rows > 0;
        }
    }
}
