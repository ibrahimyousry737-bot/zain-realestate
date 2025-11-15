using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Models;
using Zain_Elhilaly.Services;

namespace Zain_Elhilaly.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewsController(IReviewService reviewService, UserManager<ApplicationUser> userManager)
        {
            _reviewService = reviewService;
            _userManager = userManager;
        }

        /// <summary>
        /// الحصول على جميع التقييمات
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<ReviewResponseDto>>> GetReviews()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();
            return Ok(reviews);
        }

        /// <summary>
        /// الحصول على تقييم محدد
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewResponseDto>> GetReview(int id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);

            if (review == null)
                return NotFound(new { message = "التقييم غير موجود" });

            return Ok(review);
        }

        /// <summary>
        /// الحصول على تقييمات عقار محدد
        /// </summary>
        [HttpGet("property/{propertyId}")]
        public async Task<ActionResult<List<ReviewResponseDto>>> GetReviewsByProperty(int propertyId)
        {
            var reviews = await _reviewService.GetReviewsByPropertyIdAsync(propertyId);
            return Ok(reviews);
        }

        /// <summary>
        /// الحصول على تقييمات مستخدم محدد
        /// </summary>
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<ReviewResponseDto>>> GetReviewsByUser(string userId)
        {
            var reviews = await _reviewService.GetReviewsByUserIdAsync(userId);
            return Ok(reviews);
        }

        /// <summary>
        /// الحصول على متوسط التقييمات لعقار محدد
        /// </summary>
        [HttpGet("property/{propertyId}/average-rating")]
        public async Task<ActionResult<double>> GetAverageRating(int propertyId)
        {
            var averageRating = await _reviewService.GetAverageRatingByPropertyIdAsync(propertyId);
            return Ok(new { propertyId, averageRating });
        }

        /// <summary>
        /// الحصول على عدد التقييمات لعقار محدد
        /// </summary>
        [HttpGet("property/{propertyId}/count")]
        public async Task<ActionResult<int>> GetReviewCount(int propertyId)
        {
            var count = await _reviewService.GetReviewCountByPropertyIdAsync(propertyId);
            return Ok(new { propertyId, count });
        }

        /// <summary>
        /// إنشاء تقييم جديد (يتطلب تسجيل الدخول)
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ReviewResponseDto>> CreateReview(ReviewCreateDto reviewDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "يجب تسجيل الدخول أولاً" });
                }

                var createdReview = await _reviewService.CreateReviewAsync(reviewDto, userId);
                return CreatedAtAction(nameof(GetReview), new { id = createdReview.Id }, createdReview);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"خطأ في إنشاء التقييم: {ex.Message}" });
            }
        }

        /// <summary>
        /// تحديث تقييم (يتطلب تسجيل الدخول - فقط صاحب التقييم)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<ReviewResponseDto>> UpdateReview(int id, ReviewUpdateDto reviewDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "يجب تسجيل الدخول أولاً" });
                }

                var updatedReview = await _reviewService.UpdateReviewAsync(id, reviewDto, userId);

                if (updatedReview == null)
                    return NotFound(new { message = "التقييم غير موجود" });

                return Ok(updatedReview);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"خطأ في تحديث التقييم: {ex.Message}" });
            }
        }

        /// <summary>
        /// حذف تقييم (يتطلب تسجيل الدخول - فقط صاحب التقييم)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> DeleteReview(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "يجب تسجيل الدخول أولاً" });
                }

                var result = await _reviewService.DeleteReviewAsync(id, userId);

                if (!result)
                    return NotFound(new { message = "التقييم غير موجود" });

                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"خطأ في حذف التقييم: {ex.Message}" });
            }
        }
    }
}





