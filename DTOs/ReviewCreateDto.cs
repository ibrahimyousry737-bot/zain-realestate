using System.ComponentModel.DataAnnotations;

namespace Zain_Elhilaly.DTOs
{
    public class ReviewCreateDto
    {
        [Required(ErrorMessage = "التعليق مطلوب")]
        [StringLength(1000, ErrorMessage = "التعليق يجب ألا يتجاوز 1000 حرف")]
        public string Comment { get; set; } = string.Empty;

        [Required(ErrorMessage = "التقييم مطلوب")]
        [Range(1, 5, ErrorMessage = "التقييم يجب أن يكون بين 1 و 5")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "معرف العقار مطلوب")]
        public int PropertyId { get; set; }
    }
}





