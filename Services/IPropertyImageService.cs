using Zain_Elhilaly.DTOs;

namespace Zain_Elhilaly.Services
{
    public interface IPropertyImageService
    {
        Task<List<PropertyImageResponseDto>> GetAllPropertyImagesAsync();
        Task<PropertyImageResponseDto?> GetPropertyImageByIdAsync(int id);
        Task<List<PropertyImageResponseDto>> GetPropertyImagesByPropertyIdAsync(int propertyId);
        Task<PropertyImageResponseDto> CreatePropertyImageAsync(PropertyImageCreateDto imageDto);
        Task<PropertyImageResponseDto?> UpdatePropertyImageAsync(int id, PropertyImageUpdateDto imageDto);
        Task<bool> DeletePropertyImageAsync(int id);
        Task<bool> SetMainImageAsync(int propertyId, int imageId);
        Task<bool> ReorderImagesAsync(int propertyId, List<int> imageIds);
    }
}





