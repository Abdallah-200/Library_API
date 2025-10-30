using Microsoft.AspNetCore.Identity;

namespace Library_API.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
