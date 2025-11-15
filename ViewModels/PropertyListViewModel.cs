using Zain_Elhilaly.DTOs;

namespace Zain_Elhilaly.ViewModels
{
    public class PropertyListViewModel
    {
        public PropertyFilterDto Filter { get; set; } = new();
        public PagedResult<PropertyResponseDto> Results { get; set; } = new();
        public PropertyFilterOptionsDto Options { get; set; } = new();
    }
}

