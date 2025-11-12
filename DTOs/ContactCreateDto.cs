using System.ComponentModel.DataAnnotations;

namespace Zain_Elhilaly.DTOs
{
    public class ContactCreateDto
    {
        [Required(ErrorMessage = "الاسم مطلوب")]
        [StringLength(100, ErrorMessage = "الاسم يجب ألا يتجاوز 100 حرف")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        public string Email { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "رقم الهاتف يجب ألا يتجاوز 20 رقم")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "الرسالة مطلوبة")]
        [StringLength(500, ErrorMessage = "الرسالة يجب ألا تتجاوز 500 حرف")]
        public string Message { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "الموضوع يجب ألا يتجاوز 50 حرف")]
        public string Subject { get; set; } = "General Inquiry";
    }
}

