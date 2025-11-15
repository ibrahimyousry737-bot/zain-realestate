using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Zain_Elhilaly.ViewModels.Admin
{
    public class AdminUserCreateViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        public List<string> SelectedRoles { get; set; } = new();

        public IReadOnlyList<string> AvailableRoles { get; set; } = new List<string>();
    }
}

