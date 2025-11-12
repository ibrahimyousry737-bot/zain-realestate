using System;
using Zain_Elhilaly.Models;

namespace Zain_Elhilaly.Models
{
    public class Favorite
    {
        public int Id { get; set; }
        public DateTime AddedDate { get; set; } = DateTime.Now;

        // Foreign keys
        public int PropertyId { get; set; }
        public string UserId { get; set; } = string.Empty;

        // Navigation properties
        public virtual Property Property { get; set; }
        public virtual ApplicationUser User { get; set; }
    }
}