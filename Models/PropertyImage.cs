using System.ComponentModel.DataAnnotations;
using Zain_Elhilaly.Models;

namespace Zain_Elhilaly.Models
{
    public class PropertyImage
    {
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        [StringLength(100)]
        public string AltText { get; set; } = string.Empty;

        public bool IsMain { get; set; }

        public int DisplayOrder { get; set; } = 0;

        // Foreign key
        public int PropertyId { get; set; }

        // Navigation property
        public virtual Property Property { get; set; }
    }
}