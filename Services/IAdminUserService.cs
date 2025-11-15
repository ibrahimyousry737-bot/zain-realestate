using System.Collections.Generic;
using System.Threading.Tasks;
using Zain_Elhilaly.ViewModels.Admin;

namespace Zain_Elhilaly.Services
{
    public interface IAdminUserService
    {
        Task<IReadOnlyList<AdminUserListItemViewModel>> GetUsersAsync();
        Task<AdminUserCreateViewModel> GetCreateViewModelAsync();
        Task<AdminUserEditViewModel?> GetEditViewModelAsync(string userId);
        Task<(bool Succeeded, IEnumerable<string> Errors)> CreateUserAsync(AdminUserCreateViewModel model);
        Task<(bool Succeeded, IEnumerable<string> Errors)> UpdateUserAsync(AdminUserEditViewModel model);
        Task<(bool Succeeded, IEnumerable<string> Errors)> DeleteUserAsync(string userId);
        Task<IReadOnlyList<string>> GetAvailableRolesAsync();
    }
}

