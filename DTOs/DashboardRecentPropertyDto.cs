using System;

namespace Zain_Elhilaly.DTOs
{
    public class DashboardRecentPropertyDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime CreatedDate { get; set; }
        public string DeveloperName { get; set; } = string.Empty;
    }
}

