
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zain_Elhilaly.Models
{
    public class Developer
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [StringLength(200)]
        public string LogoUrl { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string ContactInfo { get; set; } = string.Empty;

        [StringLength(100)]
        public string Website { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        // Navigation properties
        public virtual ICollection<Property> Properties { get; set; }

        public Developer()
        {
            Properties = new HashSet<Property>();
        }
    }
}