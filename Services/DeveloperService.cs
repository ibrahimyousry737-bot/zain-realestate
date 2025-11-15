using Microsoft.EntityFrameworkCore;
using Zain_Elhilaly.Data;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Models;

namespace Zain_Elhilaly.Services
{
    public class DeveloperService : IDeveloperService
    {
        private readonly ApplicationDbContext _context;

        public DeveloperService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<DeveloperResponseDto>> GetAllDevelopersAsync()
        {
            var developers = await _context.Developers
                .Include(d => d.Properties)
                .OrderBy(d => d.Name)
                .ToListAsync();

            return developers.Select(d => new DeveloperResponseDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                LogoUrl = d.LogoUrl,
                ContactInfo = d.ContactInfo,
                Website = d.Website,
                Email = d.Email,
                Phone = d.Phone,
                PropertiesCount = d.Properties?.Count ?? 0
            }).ToList();
        }

        public async Task<DeveloperResponseDto?> GetDeveloperByIdAsync(int id)
        {
            var developer = await _context.Developers
                .Include(d => d.Properties)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (developer == null) return null;

            return new DeveloperResponseDto
            {
                Id = developer.Id,
                Name = developer.Name,
                Description = developer.Description,
                LogoUrl = developer.LogoUrl,
                ContactInfo = developer.ContactInfo,
                Website = developer.Website,
                Email = developer.Email,
                Phone = developer.Phone,
                PropertiesCount = developer.Properties?.Count ?? 0
            };
        }

        public async Task<DeveloperResponseDto> CreateDeveloperAsync(DeveloperCreateDto developerDto)
        {
            // Check if developer name already exists (unique constraint)
            var nameExists = await _context.Developers
                .AnyAsync(d => d.Name.ToLower() == developerDto.Name.ToLower());

            if (nameExists)
            {
                throw new InvalidOperationException($"المطور '{developerDto.Name}' موجود بالفعل");
            }

            var developer = new Developer
            {
                Name = developerDto.Name,
                Description = developerDto.Description,
                LogoUrl = developerDto.LogoUrl ?? string.Empty,
                ContactInfo = developerDto.ContactInfo,
                Website = developerDto.Website ?? string.Empty,
                Email = developerDto.Email ?? string.Empty,
                Phone = developerDto.Phone ?? string.Empty
            };

            _context.Developers.Add(developer);
            await _context.SaveChangesAsync();

            var createdDeveloper = await GetDeveloperByIdAsync(developer.Id);
            return createdDeveloper!;
        }

        public async Task<DeveloperResponseDto?> UpdateDeveloperAsync(int id, DeveloperUpdateDto developerDto)
        {
            var developer = await _context.Developers.FindAsync(id);
            if (developer == null) return null;

            // Check if another developer with the same name exists (excluding current developer)
            var nameExists = await _context.Developers
                .AnyAsync(d => d.Name.ToLower() == developerDto.Name.ToLower() && d.Id != id);

            if (nameExists)
            {
                throw new InvalidOperationException($"المطور '{developerDto.Name}' موجود بالفعل");
            }

            developer.Name = developerDto.Name;
            developer.Description = developerDto.Description;
            developer.LogoUrl = developerDto.LogoUrl ?? string.Empty;
            developer.ContactInfo = developerDto.ContactInfo;
            developer.Website = developerDto.Website ?? string.Empty;
            developer.Email = developerDto.Email ?? string.Empty;
            developer.Phone = developerDto.Phone ?? string.Empty;

            await _context.SaveChangesAsync();

            var updatedDeveloper = await GetDeveloperByIdAsync(developer.Id);
            return updatedDeveloper!;
        }

        public async Task<bool> DeleteDeveloperAsync(int id)
        {
            var developer = await _context.Developers
                .Include(d => d.Properties)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (developer == null) return false;

            // Check if developer has properties (DeleteBehavior.Restrict prevents deletion)
            if (developer.Properties != null && developer.Properties.Any())
            {
                throw new InvalidOperationException("لا يمكن حذف المطور لأنه يحتوي على عقارات مرتبطة به");
            }

            _context.Developers.Remove(developer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<DeveloperResponseDto>> SearchDevelopersByNameAsync(string name)
        {
            var developers = await _context.Developers
                .Include(d => d.Properties)
                .Where(d => d.Name.Contains(name) || d.Name.ToLower().Contains(name.ToLower()))
                .OrderBy(d => d.Name)
                .ToListAsync();

            return developers.Select(d => new DeveloperResponseDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                LogoUrl = d.LogoUrl,
                ContactInfo = d.ContactInfo,
                Website = d.Website,
                Email = d.Email,
                Phone = d.Phone,
                PropertiesCount = d.Properties?.Count ?? 0
            }).ToList();
        }
    }
}



