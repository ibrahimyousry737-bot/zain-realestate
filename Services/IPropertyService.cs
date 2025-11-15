using Zain_Elhilaly.DTOs;

namespace Zain_Elhilaly.Services
{
    public interface IPropertyService
    {
        Task<List<PropertyResponseDto>> GetAllPropertiesAsync();
        Task<PropertyResponseDto?> GetPropertyByIdAsync(int id);
        Task<PropertyResponseDto> CreatePropertyAsync(PropertyCreateDto propertyDto);
        Task<PropertyResponseDto?> UpdatePropertyAsync(int id, PropertyUpdateDto propertyDto);
        Task<bool> DeletePropertyAsync(int id);
        Task<PagedResult<PropertyResponseDto>> SearchAndFilterPropertiesAsync(PropertyFilterDto filter);
        Task<PropertyFilterOptionsDto> GetFilterOptionsAsync();
    }
}