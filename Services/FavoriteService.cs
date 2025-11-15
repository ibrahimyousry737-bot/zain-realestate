using Microsoft.EntityFrameworkCore;
using Zain_Elhilaly.Data;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Models;

namespace Zain_Elhilaly.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly ApplicationDbContext _context;

        public FavoriteService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<FavoriteResponseDto>> GetAllFavoritesAsync()
        {
            var favorites = await _context.Favorites
                .Include(f => f.Property)
                    .ThenInclude(p => p.Developer)
                .Include(f => f.User)
                .OrderByDescending(f => f.AddedDate)
                .ToListAsync();

            return favorites.Select(f => new FavoriteResponseDto
            {
                Id = f.Id,
                AddedDate = f.AddedDate,
                PropertyId = f.PropertyId,
                UserId = f.UserId,
                UserName = f.User?.UserName ?? string.Empty,
                UserFullName = f.User?.FullName ?? string.Empty,
                Property = f.Property != null ? new PropertyResponseDto
                {
                    Id = f.Property.Id,
                    Name = f.Property.Name,
                    Description = f.Property.Description,
                    Location = f.Property.Location,
                    Price = f.Property.Price,
                    Type = f.Property.Type,
                    Status = f.Property.Status,
                    Bedrooms = f.Property.Bedrooms,
                    Bathrooms = f.Property.Bathrooms,
                    Area = f.Property.Area,
                    CompletionDate = f.Property.CompletionDate,
                    ProjectName = f.Property.ProjectName,
                    CreatedDate = f.Property.CreatedDate,
                    UpdatedDate = f.Property.UpdatedDate,
                    DeveloperName = f.Property.Developer?.Name ?? string.Empty
                } : null
            }).ToList();
        }

        public async Task<FavoriteResponseDto?> GetFavoriteByIdAsync(int id)
        {
            var favorite = await _context.Favorites
                .Include(f => f.Property)
                    .ThenInclude(p => p.Developer)
                .Include(f => f.User)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (favorite == null) return null;

            return new FavoriteResponseDto
            {
                Id = favorite.Id,
                AddedDate = favorite.AddedDate,
                PropertyId = favorite.PropertyId,
                UserId = favorite.UserId,
                UserName = favorite.User?.UserName ?? string.Empty,
                UserFullName = favorite.User?.FullName ?? string.Empty,
                Property = favorite.Property != null ? new PropertyResponseDto
                {
                    Id = favorite.Property.Id,
                    Name = favorite.Property.Name,
                    Description = favorite.Property.Description,
                    Location = favorite.Property.Location,
                    Price = favorite.Property.Price,
                    Type = favorite.Property.Type,
                    Status = favorite.Property.Status,
                    Bedrooms = favorite.Property.Bedrooms,
                    Bathrooms = favorite.Property.Bathrooms,
                    Area = favorite.Property.Area,
                    CompletionDate = favorite.Property.CompletionDate,
                    ProjectName = favorite.Property.ProjectName,
                    CreatedDate = favorite.Property.CreatedDate,
                    UpdatedDate = favorite.Property.UpdatedDate,
                    DeveloperName = favorite.Property.Developer?.Name ?? string.Empty
                } : null
            };
        }

        public async Task<List<FavoriteResponseDto>> GetFavoritesByUserIdAsync(string userId)
        {
            var favorites = await _context.Favorites
                .Include(f => f.Property)
                    .ThenInclude(p => p.Developer)
                .Include(f => f.User)
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.AddedDate)
                .ToListAsync();

            return favorites.Select(f => new FavoriteResponseDto
            {
                Id = f.Id,
                AddedDate = f.AddedDate,
                PropertyId = f.PropertyId,
                UserId = f.UserId,
                UserName = f.User?.UserName ?? string.Empty,
                UserFullName = f.User?.FullName ?? string.Empty,
                Property = f.Property != null ? new PropertyResponseDto
                {
                    Id = f.Property.Id,
                    Name = f.Property.Name,
                    Description = f.Property.Description,
                    Location = f.Property.Location,
                    Price = f.Property.Price,
                    Type = f.Property.Type,
                    Status = f.Property.Status,
                    Bedrooms = f.Property.Bedrooms,
                    Bathrooms = f.Property.Bathrooms,
                    Area = f.Property.Area,
                    CompletionDate = f.Property.CompletionDate,
                    ProjectName = f.Property.ProjectName,
                    CreatedDate = f.Property.CreatedDate,
                    UpdatedDate = f.Property.UpdatedDate,
                    DeveloperName = f.Property.Developer?.Name ?? string.Empty
                } : null
            }).ToList();
        }

        public async Task<List<FavoriteResponseDto>> GetFavoritesByPropertyIdAsync(int propertyId)
        {
            var favorites = await _context.Favorites
                .Include(f => f.Property)
                    .ThenInclude(p => p.Developer)
                .Include(f => f.User)
                .Where(f => f.PropertyId == propertyId)
                .OrderByDescending(f => f.AddedDate)
                .ToListAsync();

            return favorites.Select(f => new FavoriteResponseDto
            {
                Id = f.Id,
                AddedDate = f.AddedDate,
                PropertyId = f.PropertyId,
                UserId = f.UserId,
                UserName = f.User?.UserName ?? string.Empty,
                UserFullName = f.User?.FullName ?? string.Empty,
                Property = f.Property != null ? new PropertyResponseDto
                {
                    Id = f.Property.Id,
                    Name = f.Property.Name,
                    Description = f.Property.Description,
                    Location = f.Property.Location,
                    Price = f.Property.Price,
                    Type = f.Property.Type,
                    Status = f.Property.Status,
                    Bedrooms = f.Property.Bedrooms,
                    Bathrooms = f.Property.Bathrooms,
                    Area = f.Property.Area,
                    CompletionDate = f.Property.CompletionDate,
                    ProjectName = f.Property.ProjectName,
                    CreatedDate = f.Property.CreatedDate,
                    UpdatedDate = f.Property.UpdatedDate,
                    DeveloperName = f.Property.Developer?.Name ?? string.Empty
                } : null
            }).ToList();
        }

        public async Task<FavoriteResponseDto> AddFavoriteAsync(int propertyId, string userId)
        {
            // Validate that the property exists
            var propertyExists = await _context.Properties.AnyAsync(p => p.Id == propertyId);
            if (!propertyExists)
            {
                throw new InvalidOperationException($"العقار برقم {propertyId} غير موجود");
            }

            // Validate that the user exists
            var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                throw new InvalidOperationException("المستخدم غير موجود");
            }

            // Check if already favorited (unique constraint)
            var existingFavorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.PropertyId == propertyId && f.UserId == userId);

            if (existingFavorite != null)
            {
                throw new InvalidOperationException("هذا العقار موجود بالفعل في المفضلة");
            }

            var favorite = new Favorite
            {
                PropertyId = propertyId,
                UserId = userId,
                AddedDate = DateTime.UtcNow
            };

            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();

            var createdFavorite = await GetFavoriteByIdAsync(favorite.Id);
            return createdFavorite!;
        }

        public async Task<bool> RemoveFavoriteAsync(int propertyId, string userId)
        {
            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.PropertyId == propertyId && f.UserId == userId);

            if (favorite == null) return false;

            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsFavoriteAsync(int propertyId, string userId)
        {
            return await _context.Favorites
                .AnyAsync(f => f.PropertyId == propertyId && f.UserId == userId);
        }

        public async Task<int> GetFavoriteCountByPropertyIdAsync(int propertyId)
        {
            return await _context.Favorites
                .CountAsync(f => f.PropertyId == propertyId);
        }

        public async Task<int> GetFavoriteCountByUserIdAsync(string userId)
        {
            return await _context.Favorites
                .CountAsync(f => f.UserId == userId);
        }
    }
}





