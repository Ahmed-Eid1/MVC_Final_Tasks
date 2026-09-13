using Microsoft.EntityFrameworkCore;
using MVC2.Models.Entities;
using System.Data;

namespace MVC2.Models.Database
{
    public class AppDbContext:DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=DESKTOP-H4MCNUM\\SQLEXPRESS;initial catalog=AppDB;integrated security=true; trustservercertificate=true");
        }   
        public DbSet<Employee> Employees { get; set; }
    }
}
