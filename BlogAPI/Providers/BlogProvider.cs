using BlogAPI.Models;
using BlogAPI.Repositories;

namespace BlogAPI.Providers
{
    public class BlogProvider : IBlogProvider
    {
        private readonly IBlogRepository _blogRepository;

        public BlogProvider(IBlogRepository blogRepository)
        {
            _blogRepository = blogRepository;
        }

        public async Task<int> CreateBlogAsync(Blog blog)
        {
            return await _blogRepository.CreateBlogAsync(blog);
        }

        public async Task<Blog?> GetBlogByIdAsync(int id)
        {
            return await _blogRepository.GetBlogByIdAsync(id);
        }

        public async Task<IEnumerable<Blog>> GetAllBlogsAsync()
        {
            return await _blogRepository.GetAllBlogsAsync();
        }

        public async Task<bool> UpdateBlogAsync(Blog blog)
        {
            return await _blogRepository.UpdateBlogAsync(blog);
        }

        public async Task<bool> DeleteBlogAsync(int id)
        {
            return await _blogRepository.DeleteBlogAsync(id);
        }
    }
}
