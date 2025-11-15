using Microsoft.EntityFrameworkCore;
using Zain_Elhilaly.Data;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Models;

namespace Zain_Elhilaly.Services
{
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext _context;

        public ReviewService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ReviewResponseDto>> GetAllReviewsAsync()
        {
            var reviews = await _context.Reviews
                .Include(r => r.Property)
                .Include(r => r.User)
                .OrderByDescending(r => r.ReviewDate)
                .ToListAsync();

            return reviews.Select(r => new ReviewResponseDto
            {
                Id = r.Id,
                Comment = r.Comment,
                Rating = r.Rating,
                ReviewDate = r.ReviewDate,
                PropertyId = r.PropertyId,
                PropertyName = r.Property?.Name ?? string.Empty,
                UserId = r.UserId,
                UserName = r.User?.UserName ?? string.Empty,
                UserFullName = r.User?.FullName ?? string.Empty
            }).ToList();
        }

        public async Task<ReviewResponseDto?> GetReviewByIdAsync(int id)
        {
            var review = await _context.Reviews
                .Include(r => r.Property)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null) return null;

            return new ReviewResponseDto
            {
                Id = review.Id,
                Comment = review.Comment,
                Rating = review.Rating,
                ReviewDate = review.ReviewDate,
                PropertyId = review.PropertyId,
                PropertyName = review.Property?.Name ?? string.Empty,
                UserId = review.UserId,
                UserName = review.User?.UserName ?? string.Empty,
                UserFullName = review.User?.FullName ?? string.Empty
            };
        }

        public async Task<List<ReviewResponseDto>> GetReviewsByPropertyIdAsync(int propertyId)
        {
            var reviews = await _context.Reviews
                .Include(r => r.Property)
                .Include(r => r.User)
                .Where(r => r.PropertyId == propertyId)
                .OrderByDescending(r => r.ReviewDate)
                .ToListAsync();

            return reviews.Select(r => new ReviewResponseDto
            {
                Id = r.Id,
                Comment = r.Comment,
                Rating = r.Rating,
                ReviewDate = r.ReviewDate,
                PropertyId = r.PropertyId,
                PropertyName = r.Property?.Name ?? string.Empty,
                UserId = r.UserId,
                UserName = r.User?.UserName ?? string.Empty,
                UserFullName = r.User?.FullName ?? string.Empty
            }).ToList();
        }

        public async Task<List<ReviewResponseDto>> GetReviewsByUserIdAsync(string userId)
        {
            var reviews = await _context.Reviews
                .Include(r => r.Property)
                .Include(r => r.User)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.ReviewDate)
                .ToListAsync();

            return reviews.Select(r => new ReviewResponseDto
            {
                Id = r.Id,
                Comment = r.Comment,
                Rating = r.Rating,
                ReviewDate = r.ReviewDate,
                PropertyId = r.PropertyId,
                PropertyName = r.Property?.Name ?? string.Empty,
                UserId = r.UserId,
                UserName = r.User?.UserName ?? string.Empty,
                UserFullName = r.User?.FullName ?? string.Empty
            }).ToList();
        }

        public async Task<ReviewResponseDto> CreateReviewAsync(ReviewCreateDto reviewDto, string userId)
        {
            // Validate that the property exists
            var propertyExists = await _context.Properties.AnyAsync(p => p.Id == reviewDto.PropertyId);
            if (!propertyExists)
            {
                throw new InvalidOperationException($"العقار برقم {reviewDto.PropertyId} غير موجود");
            }

            // Validate that the user exists
            var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                throw new InvalidOperationException("المستخدم غير موجود");
            }

            // Check if user already reviewed this property (optional - can allow multiple reviews)
            // var existingReview = await _context.Reviews
            //     .FirstOrDefaultAsync(r => r.PropertyId == reviewDto.PropertyId && r.UserId == userId);
            // if (existingReview != null)
            // {
            //     throw new InvalidOperationException("لقد قمت بتقييم هذا العقار من قبل");
            // }

            var review = new Review
            {
                Comment = reviewDto.Comment,
                Rating = reviewDto.Rating,
                PropertyId = reviewDto.PropertyId,
                UserId = userId,
                ReviewDate = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            var createdReview = await GetReviewByIdAsync(review.Id);
            return createdReview!;
        }

        public async Task<ReviewResponseDto?> UpdateReviewAsync(int id, ReviewUpdateDto reviewDto, string userId)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return null;

            // Check if the user owns this review
            if (review.UserId != userId)
            {
                throw new UnauthorizedAccessException("ليس لديك صلاحية لتعديل هذا التقييم");
            }

            review.Comment = reviewDto.Comment;
            review.Rating = reviewDto.Rating;

            await _context.SaveChangesAsync();

            var updatedReview = await GetReviewByIdAsync(review.Id);
            return updatedReview!;
        }

        public async Task<bool> DeleteReviewAsync(int id, string userId)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return false;

            // Check if the user owns this review (or is admin - you can add role check here)
            if (review.UserId != userId)
            {
                throw new UnauthorizedAccessException("ليس لديك صلاحية لحذف هذا التقييم");
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<double> GetAverageRatingByPropertyIdAsync(int propertyId)
        {
            var averageRating = await _context.Reviews
                .Where(r => r.PropertyId == propertyId)
                .AverageAsync(r => (double?)r.Rating) ?? 0.0;

            return Math.Round(averageRating, 2);
        }

        public async Task<int> GetReviewCountByPropertyIdAsync(int propertyId)
        {
            return await _context.Reviews
                .CountAsync(r => r.PropertyId == propertyId);
        }
    }
}





