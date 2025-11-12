using System.ComponentModel.DataAnnotations;

namespace Zain_Elhilaly.DTOs
{
    public class PropertyCreateDto
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = string.Empty;

        [Range(0, 50)]
        public int Bedrooms { get; set; }

        [Range(0, 20)]
        public int Bathrooms { get; set; }

        [Range(0, double.MaxValue)]
        public double Area { get; set; }

        public DateTime? CompletionDate { get; set; }

        [StringLength(100)]
        public string ProjectName { get; set; } = string.Empty;

        public int DeveloperId { get; set; }
    }
}