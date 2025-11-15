using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zain_Elhilaly.Services;
using Zain_Elhilaly.ViewModels.Admin;

namespace Zain_Elhilaly.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly IAdminUserService _adminUserService;

        public UsersController(IAdminUserService adminUserService)
        {
            _adminUserService = adminUserService;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _adminUserService.GetUsersAsync();
            return View(users);
        }

        public async Task<IActionResult> Create()
        {
            var model = await _adminUserService.GetCreateViewModelAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminUserCreateViewModel model)
        {
            model.SelectedRoles ??= new List<string>();

            if (!ModelState.IsValid)
            {
                model.AvailableRoles = await _adminUserService.GetAvailableRolesAsync();
                return View(model);
            }

            var (succeeded, errors) = await _adminUserService.CreateUserAsync(model);
            if (!succeeded)
            {
                foreach (var error in errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
                model.AvailableRoles = await _adminUserService.GetAvailableRolesAsync();
                return View(model);
            }

            TempData["Success"] = "User created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(string id)
        {
            var model = await _adminUserService.GetEditViewModelAsync(id);
            if (model == null) return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AdminUserEditViewModel model)
        {
            model.SelectedRoles ??= new List<string>();

            if (!ModelState.IsValid)
            {
                model.AvailableRoles = await _adminUserService.GetAvailableRolesAsync();
                return View(model);
            }

            var (succeeded, errors) = await _adminUserService.UpdateUserAsync(model);
            if (!succeeded)
            {
                foreach (var error in errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
                model.AvailableRoles = await _adminUserService.GetAvailableRolesAsync();
                return View(model);
            }

            TempData["Success"] = "User updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var (succeeded, errors) = await _adminUserService.DeleteUserAsync(id);
            if (succeeded)
            {
                TempData["Success"] = "User deleted successfully.";
            }
            else
            {
                TempData["Error"] = string.Join("; ", errors);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

