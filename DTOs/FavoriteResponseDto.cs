namespace Zain_Elhilaly.DTOs
{
    public class FavoriteResponseDto
    {
        public int Id { get; set; }
        public DateTime AddedDate { get; set; }
        public int PropertyId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;
        public PropertyResponseDto? Property { get; set; }
    }
}



