using System.ComponentModel.DataAnnotations;

namespace Zain_Elhilaly.DTOs
{
    public class PropertyUpdateDto
    {
        [Required(ErrorMessage = "الاسم مطلوب")]
        [StringLength(200, ErrorMessage = "الاسم يجب ألا يتجاوز 200 حرف")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "الوصف مطلوب")]
        [StringLength(1000, ErrorMessage = "الوصف يجب ألا يتجاوز 1000 حرف")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "الموقع مطلوب")]
        [StringLength(200, ErrorMessage = "الموقع يجب ألا يتجاوز 200 حرف")]
        public string Location { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "السعر يجب أن يكون أكبر من أو يساوي 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "النوع مطلوب")]
        [StringLength(50, ErrorMessage = "النوع يجب ألا يتجاوز 50 حرف")]
        public string Type { get; set; } = string.Empty;

        [Required(ErrorMessage = "الحالة مطلوبة")]
        [StringLength(50, ErrorMessage = "الحالة يجب ألا تتجاوز 50 حرف")]
        public string Status { get; set; } = string.Empty;

        [Range(0, 50, ErrorMessage = "عدد غرف النوم يجب أن يكون بين 0 و 50")]
        public int Bedrooms { get; set; }

        [Range(0, 20, ErrorMessage = "عدد الحمامات يجب أن يكون بين 0 و 20")]
        public int Bathrooms { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "المساحة يجب أن تكون أكبر من أو تساوي 0")]
        public double Area { get; set; }

        public DateTime? CompletionDate { get; set; }

        [StringLength(100, ErrorMessage = "اسم المشروع يجب ألا يتجاوز 100 حرف")]
        public string ProjectName { get; set; } = string.Empty;

        [Required(ErrorMessage = "معرف المطور مطلوب")]
        public int DeveloperId { get; set; }
    }
}





