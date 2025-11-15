using Zain_Elhilaly.DTOs;

namespace Zain_Elhilaly.Services
{
    public interface IFavoriteService
    {
        Task<List<FavoriteResponseDto>> GetAllFavoritesAsync();
        Task<FavoriteResponseDto?> GetFavoriteByIdAsync(int id);
        Task<List<FavoriteResponseDto>> GetFavoritesByUserIdAsync(string userId);
        Task<List<FavoriteResponseDto>> GetFavoritesByPropertyIdAsync(int propertyId);
        Task<FavoriteResponseDto> AddFavoriteAsync(int propertyId, string userId);
        Task<bool> RemoveFavoriteAsync(int propertyId, string userId);
        Task<bool> IsFavoriteAsync(int propertyId, string userId);
        Task<int> GetFavoriteCountByPropertyIdAsync(int propertyId);
        Task<int> GetFavoriteCountByUserIdAsync(string userId);
    }
}





