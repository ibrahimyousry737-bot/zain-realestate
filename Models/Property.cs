using Microsoft.AspNetCore.Mvc.ViewEngines;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Zain_Elhilaly.Models;

namespace Zain_Elhilaly.Models
{
    public class Property
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        [StringLength(200)]
        public string Location { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; } // Apartment, Villa, Office, etc.

        [Required]
        [StringLength(50)]
        public string Status { get; set; } // Under Construction, Ready, OffPlan

        [Range(0, 20)]
        public int Bedrooms { get; set; }

        [Range(0, 20)]
        public int Bathrooms { get; set; }

        [Range(0, double.MaxValue)]
        public double Area { get; set; }

        public DateTime? CompletionDate { get; set; }

        [StringLength(100)]
        public string ProjectName { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime UpdatedDate { get; set; } = DateTime.Now;

        // Foreign keys
        public int DeveloperId { get; set; }

        // Navigation properties
        public virtual Developer Developer { get; set; }
        public virtual ICollection<PropertyImage> Images { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
        public virtual ICollection<Favorite> Favorites { get; set; }

        public Property()
        {
            Images = new HashSet<PropertyImage>();
            Reviews = new HashSet<Review>();
            Favorites = new HashSet<Favorite>();
        }
    }
}