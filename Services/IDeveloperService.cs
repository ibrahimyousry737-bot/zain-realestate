using Zain_Elhilaly.DTOs;

namespace Zain_Elhilaly.Services
{
    public interface IDeveloperService
    {
        Task<List<DeveloperResponseDto>> GetAllDevelopersAsync();
        Task<DeveloperResponseDto?> GetDeveloperByIdAsync(int id);
        Task<DeveloperResponseDto> CreateDeveloperAsync(DeveloperCreateDto developerDto);
        Task<DeveloperResponseDto?> UpdateDeveloperAsync(int id, DeveloperUpdateDto developerDto);
        Task<bool> DeleteDeveloperAsync(int id);
        Task<List<DeveloperResponseDto>> SearchDevelopersByNameAsync(string name);
    }
}



