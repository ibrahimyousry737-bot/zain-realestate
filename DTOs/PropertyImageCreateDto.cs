using System.ComponentModel.DataAnnotations;

namespace Zain_Elhilaly.DTOs
{
    public class PropertyImageCreateDto
    {
        [Required(ErrorMessage = "معرف العقار مطلوب")]
        public int PropertyId { get; set; }

        [Required(ErrorMessage = "رابط الصورة مطلوب")]
        [StringLength(500, ErrorMessage = "رابط الصورة يجب ألا يتجاوز 500 حرف")]
        [Url(ErrorMessage = "رابط الصورة غير صحيح")]
        public string ImageUrl { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "النص البديل يجب ألا يتجاوز 100 حرف")]
        public string AltText { get; set; } = string.Empty;

        public bool IsMain { get; set; } = false;

        public int DisplayOrder { get; set; } = 0;
    }
}





