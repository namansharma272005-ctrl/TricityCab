
using System.ComponentModel.DataAnnotations;

namespace TricityCab.ViewModels
{
    public class SettingsViewModel
    {
        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Phone, StringLength(20)]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;
    }
}
