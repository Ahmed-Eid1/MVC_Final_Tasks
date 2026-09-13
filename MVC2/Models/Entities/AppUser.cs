
using Microsoft.AspNetCore.Identity;
namespace MVC2.Models.Entities
{
    public class AppUser : IdentityUser<int>
    {
        public string? Name { get; internal set; }
        public string Address { get; set; } = string.Empty;
        
        public int Age { get; set; }
        
    }
}
