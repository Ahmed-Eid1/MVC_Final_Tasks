using System.ComponentModel.DataAnnotations;

namespace MVC2.Models.ModelVM.EmployeeVM
{
    public class RegisterEmployeeVM
    {
       
            [Required]
            public string Name { get; set; } = string.Empty;

            [Required]
            public string userName { get; set; } = string.Empty;

            public int Age { get; set; }

            [Required]
            [Phone]
            public string phoneNumber { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;
        

    }
}
