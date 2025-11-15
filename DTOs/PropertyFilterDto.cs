namespace Zain_Elhilaly.DTOs
{
    public class PropertyFilterDto
    {
        public string? SearchTerm { get; set; }
        public string? Location { get; set; }
        public string? Type { get; set; }
        public string? Status { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinBedrooms { get; set; }
        public int? MaxBedrooms { get; set; }
        public int? MinBathrooms { get; set; }
        public int? MaxBathrooms { get; set; }
        public double? MinArea { get; set; }
        public double? MaxArea { get; set; }
        public int? DeveloperId { get; set; }
        public string? SortBy { get; set; } // "price", "date", "name"
        public string? SortOrder { get; set; } // "asc", "desc"
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}





