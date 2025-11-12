using Microsoft.AspNetCore.Mvc;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Services;

namespace Zain_Elhilaly.Controllers
{
    public class DevelopersController : Controller
    {
        private readonly IDeveloperService _developerService;

        public DevelopersController(IDeveloperService developerService)
        {
            _developerService = developerService;
        }

        public async Task<IActionResult> Index()
        {
            var developers = await _developerService.GetAllDevelopersAsync();
            return View(developers);
        }
    }
}
