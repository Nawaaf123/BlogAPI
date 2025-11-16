using BlogAPI.Models;

namespace BlogAPI.Providers
{
    public interface IBlogProvider
    {
        Task<int> CreateBlogAsync(Blog blog);
        Task<Blog?> GetBlogByIdAsync(int id);
        Task<IEnumerable<Blog>> GetAllBlogsAsync();
        Task<bool> UpdateBlogAsync(Blog blog);
        Task<bool> DeleteBlogAsync(int id);
    }
}
