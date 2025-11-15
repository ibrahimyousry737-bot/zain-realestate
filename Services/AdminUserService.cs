using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Zain_Elhilaly.Models;
using Zain_Elhilaly.ViewModels.Admin;

namespace Zain_Elhilaly.Services
{
    public class AdminUserService : IAdminUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<AdminUserService> _logger;

        public AdminUserService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<AdminUserService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        public async Task<IReadOnlyList<AdminUserListItemViewModel>> GetUsersAsync()
        {
            var users = await _userManager.Users
                .AsNoTracking()
                .OrderBy(u => u.Email)
                .ToListAsync();

            var result = new List<AdminUserListItemViewModel>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new AdminUserListItemViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? string.Empty,
                    FullName = user.FullName,
                    Phone = user.Phone,
                    EmailConfirmed = user.EmailConfirmed,
                    Roles = roles.ToList()
                });
            }

            return result;
        }

        public async Task<AdminUserCreateViewModel> GetCreateViewModelAsync()
        {
            return new AdminUserCreateViewModel
            {
                AvailableRoles = await GetAvailableRolesAsync()
            };
        }

        public async Task<AdminUserEditViewModel?> GetEditViewModelAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;

            var roles = await _userManager.GetRolesAsync(user);

            return new AdminUserEditViewModel
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                FullName = user.FullName,
                Phone = user.Phone,
                EmailConfirmed = user.EmailConfirmed,
                SelectedRoles = roles.ToList(),
                AvailableRoles = await GetAvailableRolesAsync()
            };
        }

        public async Task<(bool Succeeded, IEnumerable<string> Errors)> CreateUserAsync(AdminUserCreateViewModel model)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                Phone = model.Phone,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                return (false, createResult.Errors.Select(e => e.Description));
            }

            if (model.SelectedRoles.Any())
            {
                var roleResult = await _userManager.AddToRolesAsync(user, model.SelectedRoles);
                if (!roleResult.Succeeded)
                {
                    _logger.LogWarning("Failed to assign roles to user {Email}: {Errors}", user.Email, string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                    return (false, roleResult.Errors.Select(e => e.Description));
                }
            }

            return (true, Array.Empty<string>());
        }

        public async Task<(bool Succeeded, IEnumerable<string> Errors)> UpdateUserAsync(AdminUserEditViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                return (false, new[] { "User not found." });
            }

            user.Email = model.Email;
            user.UserName = model.Email;
            user.FullName = model.FullName;
            user.Phone = model.Phone;
            user.EmailConfirmed = model.EmailConfirmed;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                return (false, updateResult.Errors.Select(e => e.Description));
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            var rolesToAdd = model.SelectedRoles.Except(currentRoles, StringComparer.OrdinalIgnoreCase).ToList();
            var rolesToRemove = currentRoles.Except(model.SelectedRoles, StringComparer.OrdinalIgnoreCase).ToList();

            if (rolesToAdd.Any())
            {
                var addResult = await _userManager.AddToRolesAsync(user, rolesToAdd);
                if (!addResult.Succeeded)
                {
                    return (false, addResult.Errors.Select(e => e.Description));
                }
            }

            if (rolesToRemove.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
                if (!removeResult.Succeeded)
                {
                    return (false, removeResult.Errors.Select(e => e.Description));
                }
            }

            return (true, Array.Empty<string>());
        }

        public async Task<(bool Succeeded, IEnumerable<string> Errors)> DeleteUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return (false, new[] { "User not found." });
            }

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var adminCount = await _userManager.GetUsersInRoleAsync("Admin");
                if (adminCount.Count <= 1)
                {
                    return (false, new[] { "Cannot delete the last administrator account." });
                }
            }

            var deleteResult = await _userManager.DeleteAsync(user);
            return deleteResult.Succeeded
                ? (true, Array.Empty<string>())
                : (false, deleteResult.Errors.Select(e => e.Description));
        }

        public async Task<IReadOnlyList<string>> GetAvailableRolesAsync()
        {
            return await _roleManager.Roles
                .Select(r => r.Name!)
                .OrderBy(name => name)
                .ToListAsync();
        }
    }
}

