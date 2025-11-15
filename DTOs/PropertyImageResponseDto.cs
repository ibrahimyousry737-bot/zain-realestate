namespace Zain_Elhilaly.DTOs
{
    public class PropertyImageResponseDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string AltText { get; set; } = string.Empty;
        public bool IsMain { get; set; }
        public int DisplayOrder { get; set; }
        public int PropertyId { get; set; }
        public string PropertyName { get; set; } = string.Empty;
    }
}



