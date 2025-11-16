using Microsoft.AspNetCore.Mvc;
using BlogAPI.Models;
using BlogAPI.Providers;
using Microsoft.AspNetCore.Authorization;

namespace BlogAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : ControllerBase
    {
        private readonly IBlogProvider _blogProvider;

        public BlogController(IBlogProvider blogProvider)
        {
            _blogProvider = blogProvider;
        }

        // CREATE BLOG --- Only Admin
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateBlog([FromBody] Blog blog)
        {
            if (blog == null)
                return BadRequest("Invalid blog payload");

            if (blog.AuthorId <= 0)
                return BadRequest("AuthorId is required");

            var newId = await _blogProvider.CreateBlogAsync(blog);

            return Ok(new
            {
                BlogId = newId,
                message = "Blog created successfully"
            });
        }

        // GET ALL BLOGS --- Anyone can see
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllBlogs()
        {
            var blogs = await _blogProvider.GetAllBlogsAsync();
            return Ok(blogs);
        }

        // GET BLOG BY ID
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBlogById(int id)
        {
            var blog = await _blogProvider.GetBlogByIdAsync(id);

            if (blog == null)
                return NotFound(new { message = "Blog not found" });

            return Ok(blog);
        }

        // UPDATE BLOG
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateBlog(int id, [FromBody] Blog blog)
        {
            blog.Id = id;

            var updated = await _blogProvider.UpdateBlogAsync(blog);

            if (!updated)
                return NotFound(new { message = "Blog update failed or not found" });

            return Ok(new { message = "Blog updated successfully" });
        }

        // DELETE BLOG
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBlog(int id)
        {
            var deleted = await _blogProvider.DeleteBlogAsync(id);

            if (!deleted)
                return NotFound(new { message = "Blog delete failed or not found" });

            return Ok(new { message = "Blog deleted successfully" });
        }
    }
}
