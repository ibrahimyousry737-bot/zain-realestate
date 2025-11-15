using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Services;

namespace Zain_Elhilaly.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoritesController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;

        public FavoritesController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        /// <summary>
        /// الحصول على جميع المفضلة (للمسؤولين)
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<FavoriteResponseDto>>> GetFavorites()
        {
            var favorites = await _favoriteService.GetAllFavoritesAsync();
            return Ok(favorites);
        }

        /// <summary>
        /// الحصول على مفضلة محددة
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<FavoriteResponseDto>> GetFavorite(int id)
        {
            var favorite = await _favoriteService.GetFavoriteByIdAsync(id);

            if (favorite == null)
                return NotFound(new { message = "المفضلة غير موجودة" });

            return Ok(favorite);
        }

        /// <summary>
        /// الحصول على مفضلة المستخدم الحالي (يتطلب تسجيل الدخول)
        /// </summary>
        [HttpGet("my-favorites")]
        [Authorize]
        public async Task<ActionResult<List<FavoriteResponseDto>>> GetMyFavorites()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "يجب تسجيل الدخول أولاً" });
            }

            var favorites = await _favoriteService.GetFavoritesByUserIdAsync(userId);
            return Ok(favorites);
        }

        /// <summary>
        /// الحصول على مفضلة مستخدم محدد
        /// </summary>
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<FavoriteResponseDto>>> GetFavoritesByUser(string userId)
        {
            var favorites = await _favoriteService.GetFavoritesByUserIdAsync(userId);
            return Ok(favorites);
        }

        /// <summary>
        /// الحصول على مفضلة عقار محدد
        /// </summary>
        [HttpGet("property/{propertyId}")]
        public async Task<ActionResult<List<FavoriteResponseDto>>> GetFavoritesByProperty(int propertyId)
        {
            var favorites = await _favoriteService.GetFavoritesByPropertyIdAsync(propertyId);
            return Ok(favorites);
        }

        /// <summary>
        /// التحقق من كون العقار في المفضلة (يتطلب تسجيل الدخول)
        /// </summary>
        [HttpGet("property/{propertyId}/check")]
        [Authorize]
        public async Task<ActionResult<bool>> CheckIsFavorite(int propertyId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "يجب تسجيل الدخول أولاً" });
            }

            var isFavorite = await _favoriteService.IsFavoriteAsync(propertyId, userId);
            return Ok(new { propertyId, isFavorite });
        }

        /// <summary>
        /// الحصول على عدد المفضلة لعقار محدد
        /// </summary>
        [HttpGet("property/{propertyId}/count")]
        public async Task<ActionResult<int>> GetFavoriteCountByProperty(int propertyId)
        {
            var count = await _favoriteService.GetFavoriteCountByPropertyIdAsync(propertyId);
            return Ok(new { propertyId, count });
        }

        /// <summary>
        /// الحصول على عدد المفضلة لمستخدم محدد
        /// </summary>
        [HttpGet("user/{userId}/count")]
        public async Task<ActionResult<int>> GetFavoriteCountByUser(string userId)
        {
            var count = await _favoriteService.GetFavoriteCountByUserIdAsync(userId);
            return Ok(new { userId, count });
        }

        /// <summary>
        /// إضافة عقار للمفضلة (يتطلب تسجيل الدخول)
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<FavoriteResponseDto>> AddFavorite(FavoriteCreateDto favoriteDto)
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

                var favorite = await _favoriteService.AddFavoriteAsync(favoriteDto.PropertyId, userId);
                return CreatedAtAction(nameof(GetFavorite), new { id = favorite.Id }, favorite);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"خطأ في إضافة المفضلة: {ex.Message}" });
            }
        }

        /// <summary>
        /// إزالة عقار من المفضلة (يتطلب تسجيل الدخول)
        /// </summary>
        [HttpDelete("property/{propertyId}")]
        [Authorize]
        public async Task<ActionResult> RemoveFavorite(int propertyId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "يجب تسجيل الدخول أولاً" });
                }

                var result = await _favoriteService.RemoveFavoriteAsync(propertyId, userId);

                if (!result)
                    return NotFound(new { message = "العقار غير موجود في المفضلة" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"خطأ في إزالة المفضلة: {ex.Message}" });
            }
        }

        /// <summary>
        /// حذف مفضلة محددة (يتطلب تسجيل الدخول - فقط صاحب المفضلة)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> DeleteFavorite(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "يجب تسجيل الدخول أولاً" });
                }

                var favorite = await _favoriteService.GetFavoriteByIdAsync(id);
                if (favorite == null)
                {
                    return NotFound(new { message = "المفضلة غير موجودة" });
                }

                // Check if the user owns this favorite
                if (favorite.UserId != userId)
                {
                    return Forbid("ليس لديك صلاحية لحذف هذه المفضلة");
                }

                var result = await _favoriteService.RemoveFavoriteAsync(favorite.PropertyId, userId);

                if (!result)
                    return NotFound(new { message = "المفضلة غير موجودة" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"خطأ في حذف المفضلة: {ex.Message}" });
            }
        }
    }
}





