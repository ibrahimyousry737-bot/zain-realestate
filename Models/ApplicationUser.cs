

    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc.ViewEngines;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    namespace Zain_Elhilaly.Models
    {
        public class ApplicationUser : IdentityUser
        {
            [Required]
            [StringLength(100)]
            public string FullName { get; set; }

            [Required]
            [StringLength(20)]
            public string Phone { get; set; }

            // Navigation properties
            public virtual ICollection<Review> Reviews { get; set; }
            public virtual ICollection<Favorite> Favorites { get; set; }

            public ApplicationUser()
            {
                Reviews = new HashSet<Review>();
                Favorites = new HashSet<Favorite>();
            }
        }
    }

