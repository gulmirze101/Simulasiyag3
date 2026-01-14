using Microsoft.AspNetCore.Identity;

namespace Simulasiyag3.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
