using System.ComponentModel.DataAnnotations;

namespace Zain_Elhilaly.DTOs
{
    public class DeveloperCreateDto
    {
        [Required(ErrorMessage = "اسم المطور مطلوب")]
        [StringLength(100, ErrorMessage = "اسم المطور يجب ألا يتجاوز 100 حرف")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "الوصف مطلوب")]
        [StringLength(500, ErrorMessage = "الوصف يجب ألا يتجاوز 500 حرف")]
        public string Description { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "رابط الشعار يجب ألا يتجاوز 200 حرف")]
        public string LogoUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "معلومات الاتصال مطلوبة")]
        [StringLength(200, ErrorMessage = "معلومات الاتصال يجب ألا تتجاوز 200 حرف")]
        public string ContactInfo { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "الموقع الإلكتروني يجب ألا يتجاوز 100 حرف")]
        [Url(ErrorMessage = "الموقع الإلكتروني غير صحيح")]
        public string Website { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        public string Email { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "رقم الهاتف يجب ألا يتجاوز 20 رقم")]
        public string Phone { get; set; } = string.Empty;
    }
}



