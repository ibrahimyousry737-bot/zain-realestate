using Microsoft.EntityFrameworkCore;
using Zain_Elhilaly.Data;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Models;

namespace Zain_Elhilaly.Services
{
    public class PropertyImageService : IPropertyImageService
    {
        private readonly ApplicationDbContext _context;

        public PropertyImageService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PropertyImageResponseDto>> GetAllPropertyImagesAsync()
        {
            var images = await _context.PropertyImages
                .Include(pi => pi.Property)
                .OrderBy(pi => pi.PropertyId)
                .ThenBy(pi => pi.DisplayOrder)
                .ToListAsync();

            return images.Select(pi => new PropertyImageResponseDto
            {
                Id = pi.Id,
                ImageUrl = pi.ImageUrl,
                AltText = pi.AltText,
                IsMain = pi.IsMain,
                DisplayOrder = pi.DisplayOrder,
                PropertyId = pi.PropertyId,
                PropertyName = pi.Property?.Name ?? string.Empty
            }).ToList();
        }

        public async Task<PropertyImageResponseDto?> GetPropertyImageByIdAsync(int id)
        {
            var image = await _context.PropertyImages
                .Include(pi => pi.Property)
                .FirstOrDefaultAsync(pi => pi.Id == id);

            if (image == null) return null;

            return new PropertyImageResponseDto
            {
                Id = image.Id,
                ImageUrl = image.ImageUrl,
                AltText = image.AltText,
                IsMain = image.IsMain,
                DisplayOrder = image.DisplayOrder,
                PropertyId = image.PropertyId,
                PropertyName = image.Property?.Name ?? string.Empty
            };
        }

        public async Task<List<PropertyImageResponseDto>> GetPropertyImagesByPropertyIdAsync(int propertyId)
        {
            var images = await _context.PropertyImages
                .Include(pi => pi.Property)
                .Where(pi => pi.PropertyId == propertyId)
                .OrderBy(pi => pi.DisplayOrder)
                .ThenBy(pi => pi.Id)
                .ToListAsync();

            return images.Select(pi => new PropertyImageResponseDto
            {
                Id = pi.Id,
                ImageUrl = pi.ImageUrl,
                AltText = pi.AltText,
                IsMain = pi.IsMain,
                DisplayOrder = pi.DisplayOrder,
                PropertyId = pi.PropertyId,
                PropertyName = pi.Property?.Name ?? string.Empty
            }).ToList();
        }

        public async Task<PropertyImageResponseDto> CreatePropertyImageAsync(PropertyImageCreateDto imageDto)
        {
            // Validate that the property exists
            var propertyExists = await _context.Properties.AnyAsync(p => p.Id == imageDto.PropertyId);
            if (!propertyExists)
            {
                throw new InvalidOperationException($"العقار برقم {imageDto.PropertyId} غير موجود");
            }

            // If this is set as main image, unset other main images for this property
            if (imageDto.IsMain)
            {
                var existingMainImages = await _context.PropertyImages
                    .Where(pi => pi.PropertyId == imageDto.PropertyId && pi.IsMain)
                    .ToListAsync();

                foreach (var img in existingMainImages)
                {
                    img.IsMain = false;
                }
            }

            var image = new PropertyImage
            {
                PropertyId = imageDto.PropertyId,
                ImageUrl = imageDto.ImageUrl,
                AltText = imageDto.AltText ?? string.Empty,
                IsMain = imageDto.IsMain,
                DisplayOrder = imageDto.DisplayOrder
            };

            _context.PropertyImages.Add(image);
            await _context.SaveChangesAsync();

            var createdImage = await GetPropertyImageByIdAsync(image.Id);
            return createdImage!;
        }

        public async Task<PropertyImageResponseDto?> UpdatePropertyImageAsync(int id, PropertyImageUpdateDto imageDto)
        {
            var image = await _context.PropertyImages.FindAsync(id);
            if (image == null) return null;

            // Update fields only if provided
            if (!string.IsNullOrEmpty(imageDto.ImageUrl))
            {
                image.ImageUrl = imageDto.ImageUrl;
            }

            if (imageDto.AltText != null)
            {
                image.AltText = imageDto.AltText;
            }

            if (imageDto.DisplayOrder.HasValue)
            {
                image.DisplayOrder = imageDto.DisplayOrder.Value;
            }

            // Handle IsMain flag
            if (imageDto.IsMain.HasValue && imageDto.IsMain.Value)
            {
                // Unset other main images for this property
                var existingMainImages = await _context.PropertyImages
                    .Where(pi => pi.PropertyId == image.PropertyId && pi.Id != id && pi.IsMain)
                    .ToListAsync();

                foreach (var img in existingMainImages)
                {
                    img.IsMain = false;
                }

                image.IsMain = true;
            }
            else if (imageDto.IsMain.HasValue && !imageDto.IsMain.Value)
            {
                image.IsMain = false;
            }

            await _context.SaveChangesAsync();

            var updatedImage = await GetPropertyImageByIdAsync(image.Id);
            return updatedImage!;
        }

        public async Task<bool> DeletePropertyImageAsync(int id)
        {
            var image = await _context.PropertyImages.FindAsync(id);
            if (image == null) return false;

            _context.PropertyImages.Remove(image);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SetMainImageAsync(int propertyId, int imageId)
        {
            // Validate that the image belongs to the property
            var image = await _context.PropertyImages
                .FirstOrDefaultAsync(pi => pi.Id == imageId && pi.PropertyId == propertyId);

            if (image == null) return false;

            // Unset other main images for this property
            var existingMainImages = await _context.PropertyImages
                .Where(pi => pi.PropertyId == propertyId && pi.Id != imageId && pi.IsMain)
                .ToListAsync();

            foreach (var img in existingMainImages)
            {
                img.IsMain = false;
            }

            image.IsMain = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ReorderImagesAsync(int propertyId, List<int> imageIds)
        {
            // Validate that all images belong to the property
            var images = await _context.PropertyImages
                .Where(pi => pi.PropertyId == propertyId && imageIds.Contains(pi.Id))
                .ToListAsync();

            if (images.Count != imageIds.Count) return false;

            // Update display order based on the provided order
            for (int i = 0; i < imageIds.Count; i++)
            {
                var image = images.FirstOrDefault(img => img.Id == imageIds[i]);
                if (image != null)
                {
                    image.DisplayOrder = i;
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}





