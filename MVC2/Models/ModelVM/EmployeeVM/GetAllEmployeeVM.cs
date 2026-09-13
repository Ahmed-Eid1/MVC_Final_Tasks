namespace MVC2.Models.ModelVM.EmployeeVM
{
    public class GetAllEmployeeVM
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Path { get; set; } = string.Empty;
        public string? ImagePath { get; internal set; }
    }
}
