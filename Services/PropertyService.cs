using Microsoft.EntityFrameworkCore;
using Zain_Elhilaly.Data;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Models;

namespace Zain_Elhilaly.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly ApplicationDbContext _context;

        public PropertyService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PropertyResponseDto>> GetAllPropertiesAsync()
        {
            var properties = await _context.Properties
                .Include(p => p.Developer)
                .ToListAsync();

            return properties.Select(p => new PropertyResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Location = p.Location,
                Price = p.Price,
                Type = p.Type,
                Status = p.Status,
                Bedrooms = p.Bedrooms,
                Bathrooms = p.Bathrooms,
                Area = p.Area,
                CompletionDate = p.CompletionDate,
                ProjectName = p.ProjectName,
                CreatedDate = p.CreatedDate,
                UpdatedDate = p.UpdatedDate,
                DeveloperName = p.Developer?.Name ?? string.Empty
            }).ToList();
        }

        public async Task<PropertyResponseDto?> GetPropertyByIdAsync(int id)
        {
            var property = await _context.Properties
                .Include(p => p.Developer)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null) return null;

            return new PropertyResponseDto
            {
                Id = property.Id,
                Name = property.Name,
                Description = property.Description,
                Location = property.Location,
                Price = property.Price,
                Type = property.Type,
                Status = property.Status,
                Bedrooms = property.Bedrooms,
                Bathrooms = property.Bathrooms,
                Area = property.Area,
                CompletionDate = property.CompletionDate,
                ProjectName = property.ProjectName,
                CreatedDate = property.CreatedDate,
                UpdatedDate = property.UpdatedDate,
                DeveloperName = property.Developer?.Name ?? string.Empty
            };
        }

        public async Task<PropertyResponseDto> CreatePropertyAsync(PropertyCreateDto propertyDto)
        {
            // Validate that the developer exists
            var developerExists = await _context.Developers.AnyAsync(d => d.Id == propertyDto.DeveloperId);
            if (!developerExists)
            {
                throw new InvalidOperationException($"Developer with ID {propertyDto.DeveloperId} does not exist.");
            }

            var property = new Property
            {
                Name = propertyDto.Name,
                Description = propertyDto.Description,
                Location = propertyDto.Location,
                Price = propertyDto.Price,
                Type = propertyDto.Type,
                Status = propertyDto.Status,
                Bedrooms = propertyDto.Bedrooms,
                Bathrooms = propertyDto.Bathrooms,
                Area = propertyDto.Area,
                CompletionDate = propertyDto.CompletionDate,
                ProjectName = propertyDto.ProjectName,
                DeveloperId = propertyDto.DeveloperId,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };

            _context.Properties.Add(property);
            await _context.SaveChangesAsync();

            // Get the property with developer info for response
            var createdProperty = await GetPropertyByIdAsync(property.Id);
            return createdProperty!;
        }

        public async Task<PropertyResponseDto?> UpdatePropertyAsync(int id, PropertyUpdateDto propertyDto)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null) return null;

            // Validate that the developer exists
            var developerExists = await _context.Developers.AnyAsync(d => d.Id == propertyDto.DeveloperId);
            if (!developerExists)
            {
                throw new InvalidOperationException($"المطور برقم {propertyDto.DeveloperId} غير موجود");
            }

            property.Name = propertyDto.Name;
            property.Description = propertyDto.Description;
            property.Location = propertyDto.Location;
            property.Price = propertyDto.Price;
            property.Type = propertyDto.Type;
            property.Status = propertyDto.Status;
            property.Bedrooms = propertyDto.Bedrooms;
            property.Bathrooms = propertyDto.Bathrooms;
            property.Area = propertyDto.Area;
            property.CompletionDate = propertyDto.CompletionDate;
            property.ProjectName = propertyDto.ProjectName;
            property.DeveloperId = propertyDto.DeveloperId;
            property.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var updatedProperty = await GetPropertyByIdAsync(property.Id);
            return updatedProperty!;
        }

        public async Task<bool> DeletePropertyAsync(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null) return false;

            _context.Properties.Remove(property);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PropertyFilterOptionsDto> GetFilterOptionsAsync()
        {
            var locations = await _context.Properties
                .Where(p => !string.IsNullOrEmpty(p.Location))
                .Select(p => p.Location!)
                .Distinct()
                .OrderBy(l => l)
                .ToListAsync();

            var types = await _context.Properties
                .Where(p => !string.IsNullOrEmpty(p.Type))
                .Select(p => p.Type!)
                .Distinct()
                .OrderBy(t => t)
                .ToListAsync();

            var statuses = await _context.Properties
                .Where(p => !string.IsNullOrEmpty(p.Status))
                .Select(p => p.Status!)
                .Distinct()
                .OrderBy(s => s)
                .ToListAsync();

            var bedroomCounts = await _context.Properties
                .Select(p => p.Bedrooms)
                .Distinct()
                .OrderBy(b => b)
                .ToListAsync();

            var bathroomCounts = await _context.Properties
                .Select(p => p.Bathrooms)
                .Distinct()
                .OrderBy(b => b)
                .ToListAsync();

            return new PropertyFilterOptionsDto
            {
                Locations = locations,
                Types = types,
                Statuses = statuses,
                BedroomCounts = bedroomCounts,
                BathroomCounts = bathroomCounts
            };
        }

        public async Task<PagedResult<PropertyResponseDto>> SearchAndFilterPropertiesAsync(PropertyFilterDto filter)
        {
            var query = _context.Properties
                .Include(p => p.Developer)
                .AsQueryable();

            // Search by name, description, or location
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(p =>
                    p.Name.ToLower().Contains(searchTerm) ||
                    p.Description.ToLower().Contains(searchTerm) ||
                    p.Location.ToLower().Contains(searchTerm) ||
                    p.ProjectName.ToLower().Contains(searchTerm));
            }

            // Filter by location
            if (!string.IsNullOrWhiteSpace(filter.Location))
            {
                query = query.Where(p => p.Location.Contains(filter.Location));
            }

            // Filter by type
            if (!string.IsNullOrWhiteSpace(filter.Type))
            {
                query = query.Where(p => p.Type == filter.Type);
            }

            // Filter by status
            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(p => p.Status == filter.Status);
            }

            // Filter by price range
            if (filter.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= filter.MinPrice.Value);
            }
            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);
            }

            // Filter by bedrooms
            if (filter.MinBedrooms.HasValue)
            {
                query = query.Where(p => p.Bedrooms >= filter.MinBedrooms.Value);
            }
            if (filter.MaxBedrooms.HasValue)
            {
                query = query.Where(p => p.Bedrooms <= filter.MaxBedrooms.Value);
            }

            // Filter by bathrooms
            if (filter.MinBathrooms.HasValue)
            {
                query = query.Where(p => p.Bathrooms >= filter.MinBathrooms.Value);
            }
            if (filter.MaxBathrooms.HasValue)
            {
                query = query.Where(p => p.Bathrooms <= filter.MaxBathrooms.Value);
            }

            // Filter by area
            if (filter.MinArea.HasValue)
            {
                query = query.Where(p => p.Area >= filter.MinArea.Value);
            }
            if (filter.MaxArea.HasValue)
            {
                query = query.Where(p => p.Area <= filter.MaxArea.Value);
            }

            // Filter by developer
            if (filter.DeveloperId.HasValue)
            {
                query = query.Where(p => p.DeveloperId == filter.DeveloperId.Value);
            }

            // Sorting
            query = (filter.SortBy?.ToLower(), filter.SortOrder?.ToLower()) switch
            {
                ("price", "asc") => query.OrderBy(p => p.Price),
                ("price", "desc") => query.OrderByDescending(p => p.Price),
                ("date", "asc") => query.OrderBy(p => p.CreatedDate),
                ("date", "desc") => query.OrderByDescending(p => p.CreatedDate),
                ("name", "asc") => query.OrderBy(p => p.Name),
                ("name", "desc") => query.OrderByDescending(p => p.Name),
                _ => query.OrderByDescending(p => p.CreatedDate) // Default: newest first
            };

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Pagination
            var pageNumber = filter.PageNumber > 0 ? filter.PageNumber : 1;
            var pageSize = filter.PageSize > 0 && filter.PageSize <= 100 ? filter.PageSize : 10;

            var properties = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var items = properties.Select(p => new PropertyResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Location = p.Location,
                Price = p.Price,
                Type = p.Type,
                Status = p.Status,
                Bedrooms = p.Bedrooms,
                Bathrooms = p.Bathrooms,
                Area = p.Area,
                CompletionDate = p.CompletionDate,
                ProjectName = p.ProjectName,
                CreatedDate = p.CreatedDate,
                UpdatedDate = p.UpdatedDate,
                DeveloperName = p.Developer?.Name ?? string.Empty
            }).ToList();

            return new PagedResult<PropertyResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}