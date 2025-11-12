using Microsoft.EntityFrameworkCore;
using Zain_Elhilaly.Data;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Models;

namespace Zain_Elhilaly.Services
{
    public class BlogPostService : IBlogPostService
    {
        private readonly ApplicationDbContext _context;

        public BlogPostService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<BlogPostResponseDto>> GetAllBlogPostsAsync()
        {
            var blogPosts = await _context.BlogPosts
                .OrderByDescending(b => b.PublishDate)
                .ToListAsync();

            return blogPosts.Select(b => new BlogPostResponseDto
            {
                Id = b.Id,
                Title = b.Title,
                Content = b.Content,
                Author = b.Author,
                PublishDate = b.PublishDate,
                ImageUrl = b.ImageUrl,
                Excerpt = b.Excerpt,
                Category = b.Category,
                IsPublished = b.IsPublished,
                Tags = b.Tags
            }).ToList();
        }

        public async Task<BlogPostResponseDto?> GetBlogPostByIdAsync(int id)
        {
            var blogPost = await _context.BlogPosts.FindAsync(id);
            if (blogPost == null) return null;

            return new BlogPostResponseDto
            {
                Id = blogPost.Id,
                Title = blogPost.Title,
                Content = blogPost.Content,
                Author = blogPost.Author,
                PublishDate = blogPost.PublishDate,
                ImageUrl = blogPost.ImageUrl,
                Excerpt = blogPost.Excerpt,
                Category = blogPost.Category,
                IsPublished = blogPost.IsPublished,
                Tags = blogPost.Tags
            };
        }

        public async Task<BlogPostResponseDto> CreateBlogPostAsync(BlogPostCreateDto blogPostDto)
        {
            var blogPost = new BlogPost
            {
                Title = blogPostDto.Title,
                Content = blogPostDto.Content,
                Author = blogPostDto.Author,
                PublishDate = blogPostDto.PublishDate,
                ImageUrl = blogPostDto.ImageUrl,
                Excerpt = blogPostDto.Excerpt,
                Category = blogPostDto.Category,
                IsPublished = blogPostDto.IsPublished,
                Tags = blogPostDto.Tags
            };

            _context.BlogPosts.Add(blogPost);
            await _context.SaveChangesAsync();

            var createdBlogPost = await GetBlogPostByIdAsync(blogPost.Id);
            return createdBlogPost!;
        }

        public async Task<BlogPostResponseDto?> UpdateBlogPostAsync(int id, BlogPostCreateDto blogPostDto)
        {
            var blogPost = await _context.BlogPosts.FindAsync(id);
            if (blogPost == null) return null;

            blogPost.Title = blogPostDto.Title;
            blogPost.Content = blogPostDto.Content;
            blogPost.Author = blogPostDto.Author;
            blogPost.PublishDate = blogPostDto.PublishDate;
            blogPost.ImageUrl = blogPostDto.ImageUrl;
            blogPost.Excerpt = blogPostDto.Excerpt;
            blogPost.Category = blogPostDto.Category;
            blogPost.IsPublished = blogPostDto.IsPublished;
            blogPost.Tags = blogPostDto.Tags;

            await _context.SaveChangesAsync();

            var updatedBlogPost = await GetBlogPostByIdAsync(blogPost.Id);
            return updatedBlogPost!;
        }

        public async Task<bool> DeleteBlogPostAsync(int id)
        {
            var blogPost = await _context.BlogPosts.FindAsync(id);
            if (blogPost == null) return false;

            _context.BlogPosts.Remove(blogPost);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<BlogPostResponseDto>> GetPublishedBlogPostsAsync()
        {
            var blogPosts = await _context.BlogPosts
                .Where(b => b.IsPublished)
                .OrderByDescending(b => b.PublishDate)
                .ToListAsync();

            return blogPosts.Select(b => new BlogPostResponseDto
            {
                Id = b.Id,
                Title = b.Title,
                Content = b.Content,
                Author = b.Author,
                PublishDate = b.PublishDate,
                ImageUrl = b.ImageUrl,
                Excerpt = b.Excerpt,
                Category = b.Category,
                IsPublished = b.IsPublished,
                Tags = b.Tags
            }).ToList();
        }
    }
}