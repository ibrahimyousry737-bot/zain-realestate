using System;
using System.ComponentModel.DataAnnotations;

namespace Zain_Elhilaly.Models
{
    public class BlogPost
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        [Required]
        [StringLength(100)]
        public string Author { get; set; }

        public DateTime PublishDate { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        [StringLength(200)]
        public string Excerpt { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Category { get; set; } = string.Empty; // Market News, Investment Tips, etc.

        public bool IsPublished { get; set; } = true;

        public string Tags { get; set; } = string.Empty; // Comma separated tags
    }
}