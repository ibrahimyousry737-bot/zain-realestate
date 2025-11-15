using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Services;

namespace Zain_Elhilaly.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Editor,Manager")]
    public class BlogPostsController : Controller
    {
        private readonly IBlogPostService _blogService;
        private readonly IWebHostEnvironment _env;

        public BlogPostsController(IBlogPostService blogService, IWebHostEnvironment env)
        {
            _blogService = blogService;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _blogService.GetAllBlogPostsAsync();
            return View(list);
        }

        public IActionResult Create()
        {
            return View(new BlogPostCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BlogPostCreateDto dto, IFormFile? ImageFile)
        {
            if (!ModelState.IsValid) return View(dto);

            if (ImageFile != null && ImageFile.Length > 0)
            {
                dto.ImageUrl = await SaveFileAsync(ImageFile, "blog");
            }

            await _blogService.CreateBlogPostAsync(dto);
            TempData["Success"] = "تم إضافة المقال";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var post = await _blogService.GetBlogPostByIdAsync(id);
            if (post == null) return NotFound();
            return View(new BlogPostCreateDto
            {
                Title = post.Title,
                Content = post.Content,
                Author = post.Author,
                PublishDate = post.PublishDate,
                ImageUrl = post.ImageUrl,
                Excerpt = post.Excerpt,
                Category = post.Category,
                IsPublished = post.IsPublished,
                Tags = post.Tags
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BlogPostCreateDto dto, IFormFile? ImageFile)
        {
            if (!ModelState.IsValid) return View(dto);

            if (ImageFile != null && ImageFile.Length > 0)
            {
                dto.ImageUrl = await SaveFileAsync(ImageFile, "blog");
            }

            var updated = await _blogService.UpdateBlogPostAsync(id, dto);
            if (updated == null) return NotFound();
            TempData["Success"] = "تم تحديث المقال";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _blogService.DeleteBlogPostAsync(id);
            TempData["Success"] = "تم حذف المقال";
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveFileAsync(IFormFile file, string folder)
        {
            var uploadsRoot = Path.Combine(_env.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(uploadsRoot);
            var fileName = $"{System.Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(uploadsRoot, fileName);
            using (var stream = System.IO.File.Create(fullPath))
            {
                await file.CopyToAsync(stream);
            }
            return $"/uploads/{folder}/{fileName}";
        }
    }
}

