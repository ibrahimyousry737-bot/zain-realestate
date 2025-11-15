using System;

namespace Zain_Elhilaly.DTOs
{
    public class DashboardSummaryDto
    {
        public int TotalProperties { get; set; }
        public int ReadyProperties { get; set; }
        public int UnderConstructionProperties { get; set; }
        public int OffPlanProperties { get; set; }
        public int TotalDevelopers { get; set; }
        public int TotalUsers { get; set; }
        public int TotalFavorites { get; set; }
        public int TotalReviews { get; set; }
        public int NewPropertiesThisMonth { get; set; }
        public decimal AveragePropertyPrice { get; set; }
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }
}

