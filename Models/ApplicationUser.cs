using Microsoft.AspNetCore.Identity;

namespace TricityCab.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}