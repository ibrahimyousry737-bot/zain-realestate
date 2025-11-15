using Zain_Elhilaly.DTOs;

namespace Zain_Elhilaly.Services
{
    public interface IReviewService
    {
        Task<List<ReviewResponseDto>> GetAllReviewsAsync();
        Task<ReviewResponseDto?> GetReviewByIdAsync(int id);
        Task<List<ReviewResponseDto>> GetReviewsByPropertyIdAsync(int propertyId);
        Task<List<ReviewResponseDto>> GetReviewsByUserIdAsync(string userId);
        Task<ReviewResponseDto> CreateReviewAsync(ReviewCreateDto reviewDto, string userId);
        Task<ReviewResponseDto?> UpdateReviewAsync(int id, ReviewUpdateDto reviewDto, string userId);
        Task<bool> DeleteReviewAsync(int id, string userId);
        Task<double> GetAverageRatingByPropertyIdAsync(int propertyId);
        Task<int> GetReviewCountByPropertyIdAsync(int propertyId);
    }
}





