using BlogAPI.Models;

namespace BlogAPI.Repositories
{
    public interface IBlogRepository
    {
        Task<int> CreateBlogAsync(Blog blog);
        Task<Blog?> GetBlogByIdAsync(int id);
        Task<IEnumerable<Blog>> GetAllBlogsAsync();
        Task<bool> UpdateBlogAsync(Blog blog);
        Task<bool> DeleteBlogAsync(int id);
    }
}
