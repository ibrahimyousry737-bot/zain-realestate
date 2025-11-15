using Microsoft.AspNetCore.Mvc;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Services;

namespace Zain_Elhilaly.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertyImagesController : ControllerBase
    {
        private readonly IPropertyImageService _propertyImageService;

        public PropertyImagesController(IPropertyImageService propertyImageService)
        {
            _propertyImageService = propertyImageService;
        }

        /// <summary>
        /// الحصول على جميع صور العقارات
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<PropertyImageResponseDto>>> GetPropertyImages()
        {
            var images = await _propertyImageService.GetAllPropertyImagesAsync();
            return Ok(images);
        }

        /// <summary>
        /// الحصول على صورة محددة
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<PropertyImageResponseDto>> GetPropertyImage(int id)
        {
            var image = await _propertyImageService.GetPropertyImageByIdAsync(id);

            if (image == null)
                return NotFound(new { message = "الصورة غير موجودة" });

            return Ok(image);
        }

        /// <summary>
        /// الحصول على صور عقار محدد
        /// </summary>
        [HttpGet("property/{propertyId}")]
        public async Task<ActionResult<List<PropertyImageResponseDto>>> GetPropertyImagesByProperty(int propertyId)
        {
            var images = await _propertyImageService.GetPropertyImagesByPropertyIdAsync(propertyId);
            return Ok(images);
        }

        /// <summary>
        /// إضافة صورة لعقار
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<PropertyImageResponseDto>> CreatePropertyImage(PropertyImageCreateDto imageDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdImage = await _propertyImageService.CreatePropertyImageAsync(imageDto);
                return CreatedAtAction(nameof(GetPropertyImage), new { id = createdImage.Id }, createdImage);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"خطأ في إضافة الصورة: {ex.Message}" });
            }
        }

        /// <summary>
        /// تحديث صورة
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<PropertyImageResponseDto>> UpdatePropertyImage(int id, PropertyImageUpdateDto imageDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updatedImage = await _propertyImageService.UpdatePropertyImageAsync(id, imageDto);

                if (updatedImage == null)
                    return NotFound(new { message = "الصورة غير موجودة" });

                return Ok(updatedImage);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"خطأ في تحديث الصورة: {ex.Message}" });
            }
        }

        /// <summary>
        /// تحديد صورة كصورة رئيسية
        /// </summary>
        [HttpPut("property/{propertyId}/set-main/{imageId}")]
        public async Task<ActionResult> SetMainImage(int propertyId, int imageId)
        {
            var result = await _propertyImageService.SetMainImageAsync(propertyId, imageId);

            if (!result)
                return NotFound(new { message = "الصورة غير موجودة أو لا تنتمي لهذا العقار" });

            return Ok(new { message = "تم تحديد الصورة كصورة رئيسية" });
        }

        /// <summary>
        /// إعادة ترتيب صور عقار
        /// </summary>
        [HttpPut("property/{propertyId}/reorder")]
        public async Task<ActionResult> ReorderImages(int propertyId, [FromBody] List<int> imageIds)
        {
            if (imageIds == null || imageIds.Count == 0)
            {
                return BadRequest(new { message = "يجب إرسال قائمة بمعرفات الصور" });
            }

            var result = await _propertyImageService.ReorderImagesAsync(propertyId, imageIds);

            if (!result)
                return BadRequest(new { message = "فشل في إعادة ترتيب الصور. تأكد من أن جميع الصور تنتمي لهذا العقار" });

            return Ok(new { message = "تم إعادة ترتيب الصور بنجاح" });
        }

        /// <summary>
        /// حذف صورة
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePropertyImage(int id)
        {
            var result = await _propertyImageService.DeletePropertyImageAsync(id);

            if (!result)
                return NotFound(new { message = "الصورة غير موجودة" });

            return NoContent();
        }
    }
}





