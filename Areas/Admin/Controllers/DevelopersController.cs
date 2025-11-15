using System.IO;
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
    public class DevelopersController : Controller
    {
        private readonly IDeveloperService _developerService;
        private readonly IWebHostEnvironment _env;

        public DevelopersController(IDeveloperService developerService, IWebHostEnvironment env)
        {
            _developerService = developerService;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _developerService.GetAllDevelopersAsync();
            return View(list);
        }

        public IActionResult Create()
        {
            return View(new DeveloperCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DeveloperCreateDto dto, IFormFile? LogoFile)
        {
            if (!ModelState.IsValid) return View(dto);

            if (LogoFile != null && LogoFile.Length > 0)
            {
                dto.LogoUrl = await SaveFileAsync(LogoFile, "developers");
            }

            try
            {
                await _developerService.CreateDeveloperAsync(dto);
                TempData["Success"] = "تم إضافة المطوّر بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var dev = await _developerService.GetDeveloperByIdAsync(id);
            if (dev == null) return NotFound();
            return View(new DeveloperUpdateDto
            {
                Name = dev.Name,
                Description = dev.Description,
                LogoUrl = dev.LogoUrl,
                ContactInfo = dev.ContactInfo,
                Website = dev.Website,
                Email = dev.Email,
                Phone = dev.Phone
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DeveloperUpdateDto dto, IFormFile? LogoFile)
        {
            if (!ModelState.IsValid) return View(dto);

            if (LogoFile != null && LogoFile.Length > 0)
            {
                dto.LogoUrl = await SaveFileAsync(LogoFile, "developers");
            }

            try
            {
                var updated = await _developerService.UpdateDeveloperAsync(id, dto);
                if (updated == null) return NotFound();
                TempData["Success"] = "تم تحديث المطوّر";
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _developerService.DeleteDeveloperAsync(id);
                TempData["Success"] = "تم حذف المطوّر";
            }
            catch (System.Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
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
            var url = $"/uploads/{folder}/{fileName}";
            return url;
        }
    }
}

