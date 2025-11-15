using Microsoft.AspNetCore.Mvc;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Services;
using Zain_Elhilaly.ViewModels;

namespace Zain_Elhilaly.Controllers
{
    public class PropertiesController : Controller
    {
        private readonly IPropertyService _propertyService;

        public PropertiesController(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        public async Task<IActionResult> Index([FromQuery] PropertyFilterDto? filterDto)
        {
            var filter = filterDto ?? new PropertyFilterDto();
            var pagedResult = await _propertyService.SearchAndFilterPropertiesAsync(filter);
            var options = await _propertyService.GetFilterOptionsAsync();

            filter.PageNumber = pagedResult.PageNumber;
            filter.PageSize = pagedResult.PageSize;

            var viewModel = new PropertyListViewModel
            {
                Filter = filter,
                Results = pagedResult,
                Options = options
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var property = await _propertyService.GetPropertyByIdAsync(id);
            if (property == null)
            {
                return NotFound();
            }
            return View(property);
        }
    }
}
