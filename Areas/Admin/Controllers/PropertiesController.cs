using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Services;

namespace Zain_Elhilaly.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class PropertiesController : Controller
    {
        private readonly IPropertyService _propertyService;
        private readonly IDeveloperService _developerService;
        private readonly IPropertyImageService _imageService;
        private readonly IWebHostEnvironment _env;

        public PropertiesController(
            IPropertyService propertyService,
            IDeveloperService developerService,
            IPropertyImageService imageService,
            IWebHostEnvironment env)
        {
            _propertyService = propertyService;
            _developerService = developerService;
            _imageService = imageService;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var filter = new PropertyFilterDto { PageSize = 50 };
            var result = await _propertyService.SearchAndFilterPropertiesAsync(filter);
            return View(result.Items);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Developers = await _developerService.GetAllDevelopersAsync();
            return View(new PropertyCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PropertyCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Developers = await _developerService.GetAllDevelopersAsync();
                return View(dto);
            }

            await _propertyService.CreatePropertyAsync(dto);
            TempData["Success"] = "تم إنشاء العقار";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var prop = await _propertyService.GetPropertyByIdAsync(id);
            if (prop == null) return NotFound();
            ViewBag.Developers = await _developerService.GetAllDevelopersAsync();
            ViewBag.Images = await _imageService.GetPropertyImagesByPropertyIdAsync(id);
            return View(new PropertyUpdateDto
            {
                Name = prop.Name,
                Description = prop.Description,
                Location = prop.Location,
                Price = prop.Price,
                Type = prop.Type,
                Status = prop.Status,
                Bedrooms = prop.Bedrooms,
                Bathrooms = prop.Bathrooms,
                Area = prop.Area,
                CompletionDate = prop.CompletionDate,
                ProjectName = prop.ProjectName,
                DeveloperId = (await _developerService.GetAllDevelopersAsync()).FirstOrDefault(d => d.Name == prop.DeveloperName)?.Id ?? 0
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PropertyUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Developers = await _developerService.GetAllDevelopersAsync();
                ViewBag.Images = await _imageService.GetPropertyImagesByPropertyIdAsync(id);
                return View(dto);
            }

            var updated = await _propertyService.UpdatePropertyAsync(id, dto);
            if (updated == null) return NotFound();
            TempData["Success"] = "تم تحديث العقار";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _propertyService.DeletePropertyAsync(id);
            TempData["Success"] = "تم حذف العقار";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddImage(int id, IFormFile imageFile, bool isMain = false)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                TempData["Error"] = "اختر صورة صالحة";
                return RedirectToAction(nameof(Edit), new { id });
            }

            var url = await SaveFileAsync(imageFile, "properties");
            await _imageService.CreatePropertyImageAsync(new PropertyImageCreateDto
            {
                PropertyId = id,
                ImageUrl = url,
                IsMain = isMain,
                DisplayOrder = 0
            });
            TempData["Success"] = "تم إضافة الصورة";
            return RedirectToAction(nameof(Edit), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetMainImage(int id, int imageId)
        {
            await _imageService.SetMainImageAsync(id, imageId);
            TempData["Success"] = "تم تعيين الصورة الرئيسية";
            return RedirectToAction(nameof(Edit), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImage(int id, int imageId)
        {
            await _imageService.DeletePropertyImageAsync(imageId);
            TempData["Success"] = "تم حذف الصورة";
            return RedirectToAction(nameof(Edit), new { id });
        }

        private async Task<string> SaveFileAsync(IFormFile file, string folder)
        {
            var uploadsRoot = Path.Combine(_env.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(uploadsRoot);
            var fileName = $"{System.Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(uploadsRoot, fileName);
            using (var stream = System.IO.File.Create(fullPath))
            {
                await file.CopyToAsync(stream);
            }
            return $"/uploads/{folder}/{fileName}";
        }
    }
}

