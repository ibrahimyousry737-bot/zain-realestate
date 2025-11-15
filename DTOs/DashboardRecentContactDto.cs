using System;

namespace Zain_Elhilaly.DTOs
{
    public class DashboardRecentContactDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public bool IsUnread { get; set; }
    }
}

