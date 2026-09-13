using System.ComponentModel.DataAnnotations;

namespace MVC2.Models.ModelVM.EmployeeVM
{
    public class EditEmployeeVM
    {
        
        [Required]
        [MinLength(5, ErrorMessage = "Name must be at least 5 characters long.")]
        public string? Name { get; set; } = string.Empty;

        [Required]
        [Range(18, 65, ErrorMessage = "Age must be between 18 and 65.")]
        public int Age { get; set; }


        public string? ImagePath { get; set; }
        public int Id { get; internal set; }
        public IFormFile? Image { get; set; }
    }
}
