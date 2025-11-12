using Microsoft.AspNetCore.Mvc;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Services;

namespace Zain_Elhilaly.Controllers
{
    public class BlogPostsController : Controller
    {
        private readonly IBlogPostService _blogPostService;

        public BlogPostsController(IBlogPostService blogPostService)
        {
            _blogPostService = blogPostService;
        }

        public async Task<IActionResult> Index()
        {
            var blogPosts = await _blogPostService.GetPublishedBlogPostsAsync();
            return View(blogPosts);
        }

        public async Task<IActionResult> Details(int id)
        {
            var blogPost = await _blogPostService.GetBlogPostByIdAsync(id);
            if (blogPost == null)
            {
                return NotFound();
            }
            return View(blogPost);
        }
    }
}
