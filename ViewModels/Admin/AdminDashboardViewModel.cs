using System.Collections.Generic;
using Zain_Elhilaly.DTOs;

namespace Zain_Elhilaly.ViewModels.Admin
{
    public class AdminDashboardViewModel
    {
        public DashboardSummaryDto Summary { get; set; } = new();
        public IReadOnlyList<DashboardChartItemDto> PropertiesByType { get; set; } = new List<DashboardChartItemDto>();
        public IReadOnlyList<DashboardChartItemDto> PropertiesByStatus { get; set; } = new List<DashboardChartItemDto>();
        public IReadOnlyList<DashboardRecentPropertyDto> RecentProperties { get; set; } = new List<DashboardRecentPropertyDto>();
        public IReadOnlyList<DashboardRecentContactDto> RecentContacts { get; set; } = new List<DashboardRecentContactDto>();
    }
}

