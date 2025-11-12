using Zain_Elhilaly.DTOs;

namespace Zain_Elhilaly.Services
{
    public interface IBlogPostService
    {
        Task<List<BlogPostResponseDto>> GetAllBlogPostsAsync();
        Task<BlogPostResponseDto?> GetBlogPostByIdAsync(int id);
        Task<BlogPostResponseDto> CreateBlogPostAsync(BlogPostCreateDto blogPostDto);
        Task<BlogPostResponseDto?> UpdateBlogPostAsync(int id, BlogPostCreateDto blogPostDto);
        Task<bool> DeleteBlogPostAsync(int id);
        Task<List<BlogPostResponseDto>> GetPublishedBlogPostsAsync();
    }
}