using System.Collections.Generic;
using Zain_Elhilaly.DTOs;

namespace Zain_Elhilaly.ViewModels.Admin
{
    public class AdminDashboardViewModel
    {
        public DashboardSummaryDto Summary { get; set; } = new();
        public IReadOnlyList<DashboardRecentPropertyDto> RecentProperties { get; set; } = new List<DashboardRecentPropertyDto>();
        public IReadOnlyList<DashboardRecentContactDto> RecentContacts { get; set; } = new List<DashboardRecentContactDto>();

        public IReadOnlyList<PropertyChartData> PropertiesByType { get; set; } = new List<PropertyChartData>();
        public IReadOnlyList<PropertyChartData> PropertiesByStatus { get; set; } = new List<PropertyChartData>();
    }

    public class PropertyChartData
    {
        public string Label { get; set; } = string.Empty;
        public int Value { get; set; }
    }
}

