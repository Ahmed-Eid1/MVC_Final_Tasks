
using Microsoft.AspNetCore.Identity;
namespace MVC2.Models.Entities
{
    public class AppUser : IdentityUser<int>
    {
        public string Address { get; set; } = string.Empty;
    }
}
