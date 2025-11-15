using System.ComponentModel.DataAnnotations;

namespace Zain_Elhilaly.DTOs
{
    public class PropertyImageUpdateDto
    {
        [StringLength(500, ErrorMessage = "رابط الصورة يجب ألا يتجاوز 500 حرف")]
        [Url(ErrorMessage = "رابط الصورة غير صحيح")]
        public string? ImageUrl { get; set; }

        [StringLength(100, ErrorMessage = "النص البديل يجب ألا يتجاوز 100 حرف")]
        public string? AltText { get; set; }

        public bool? IsMain { get; set; }

        public int? DisplayOrder { get; set; }
    }
}





