using System.ComponentModel.DataAnnotations;
using System.Security.Principal;

namespace MVC2.Models.ModelVM.EmployeeVM
{
    public class CreateEmployeeVM
    {
        [Required]
        [MinLength(5, ErrorMessage = "Name must be at least 5 characters long.")]
        public string? Name { get; set; } 

        [Required]
        [Range(18, 65, ErrorMessage = "Age must be between 18 and 65.")]
        public int Age { get; set; }

        
        public IFormFile Image { get; set; }
    }
}
