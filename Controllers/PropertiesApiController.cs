using Microsoft.AspNetCore.Mvc;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Services;

namespace Zain_Elhilaly.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertiesApiController : ControllerBase
    {
        private readonly IPropertyService _propertyService;

        public PropertiesApiController(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        [HttpGet]
        public async Task<ActionResult<List<PropertyResponseDto>>> GetProperties()
        {
            var properties = await _propertyService.GetAllPropertiesAsync();
            return Ok(properties);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PropertyResponseDto>> GetProperty(int id)
        {
            var property = await _propertyService.GetPropertyByIdAsync(id);

            if (property == null)
                return NotFound(new { message = "العقار غير موجود" });

            return Ok(property);
        }

        [HttpPost]
        public async Task<ActionResult<PropertyResponseDto>> CreateProperty(PropertyCreateDto propertyDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdProperty = await _propertyService.CreatePropertyAsync(propertyDto);
                return CreatedAtAction(nameof(GetProperty), new { id = createdProperty.Id }, createdProperty);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
            {
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                return BadRequest(new { error = $"Database error: {errorMessage}" });
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                return BadRequest(new { error = $"Error creating property: {errorMessage}" });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PropertyResponseDto>> UpdateProperty(int id, PropertyUpdateDto propertyDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updatedProperty = await _propertyService.UpdatePropertyAsync(id, propertyDto);

                if (updatedProperty == null)
                    return NotFound(new { message = "العقار غير موجود" });

                return Ok(updatedProperty);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"خطأ في تحديث العقار: {ex.Message}" });
            }
        }

        [HttpPost("search")]
        public async Task<ActionResult<PagedResult<PropertyResponseDto>>> SearchProperties(PropertyFilterDto filter)
        {
            var result = await _propertyService.SearchAndFilterPropertiesAsync(filter);
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<ActionResult<PagedResult<PropertyResponseDto>>> SearchPropertiesGet(
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? location = null,
            [FromQuery] string? type = null,
            [FromQuery] string? status = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] int? minBedrooms = null,
            [FromQuery] int? maxBedrooms = null,
            [FromQuery] int? minBathrooms = null,
            [FromQuery] int? maxBathrooms = null,
            [FromQuery] double? minArea = null,
            [FromQuery] double? maxArea = null,
            [FromQuery] int? developerId = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortOrder = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var filter = new PropertyFilterDto
            {
                SearchTerm = searchTerm,
                Location = location,
                Type = type,
                Status = status,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                MinBedrooms = minBedrooms,
                MaxBedrooms = maxBedrooms,
                MinBathrooms = minBathrooms,
                MaxBathrooms = maxBathrooms,
                MinArea = minArea,
                MaxArea = maxArea,
                DeveloperId = developerId,
                SortBy = sortBy,
                SortOrder = sortOrder,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var result = await _propertyService.SearchAndFilterPropertiesAsync(filter);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProperty(int id)
        {
            var result = await _propertyService.DeletePropertyAsync(id);

            if (!result)
                return NotFound(new { message = "العقار غير موجود" });

            return NoContent();
        }
    }
}





