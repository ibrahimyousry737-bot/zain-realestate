using System;
using System.ComponentModel.DataAnnotations;
using Zain_Elhilaly.Models;

namespace Zain_Elhilaly.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        [StringLength(1000)]
        public string Comment { get; set; } = string.Empty;

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        public DateTime ReviewDate { get; set; } = DateTime.Now;

        // Foreign keys
        public int PropertyId { get; set; }
        public string UserId { get; set; } = string.Empty;

        // Navigation properties
        public virtual Property Property { get; set; }
        public virtual ApplicationUser User { get; set; }
    }
}