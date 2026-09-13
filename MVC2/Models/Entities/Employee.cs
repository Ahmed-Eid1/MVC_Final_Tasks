namespace MVC2.Models.Entities
{
    public class Employee
    {
        public int ID { get; set; }
        public string? Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public decimal? Salary { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        
    }
}
