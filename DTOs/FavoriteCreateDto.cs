using System.ComponentModel.DataAnnotations;

namespace Zain_Elhilaly.DTOs
{
    public class FavoriteCreateDto
    {
        [Required(ErrorMessage = "معرف العقار مطلوب")]
        public int PropertyId { get; set; }
    }
}



