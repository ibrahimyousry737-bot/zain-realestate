using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zain_Elhilaly.Services;
using Zain_Elhilaly.ViewModels.Admin;

namespace Zain_Elhilaly.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var data = await _dashboardService.GetDashboardDataAsync(cancellationToken);
            var viewModel = new AdminDashboardViewModel
            {
                Summary = data.Summary,
                PropertiesByType = data.PropertiesByType,
                PropertiesByStatus = data.PropertiesByStatus,
                RecentProperties = data.RecentProperties,
                RecentContacts = data.RecentContacts
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Refresh()
        {
            await _dashboardService.ClearCacheAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

