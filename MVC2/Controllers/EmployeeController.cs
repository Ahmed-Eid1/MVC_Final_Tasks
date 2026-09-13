using Microsoft.AspNetCore.Mvc;
using MVC2.Helper;
using MVC2.Models.Database;
using MVC2.Models.Entities;
using MVC2.Models.ModelVM.EmployeeVM;
using System.Web.Helpers;
using System.Text.Json;

namespace MVC2.Controllers
{
    public class EmployeeController : Controller
    {

        private readonly AppDbContext db;
        public EmployeeController(AppDbContext db)
        {
            this.db = db;
        }



        public IActionResult GetAll()
        {
            var emps = db.Employees.Select(e => new GetAllEmployeeVM
            {
                ID = e.ID,
                Name = e.Name,
                Age = e.Age,
                ImagePath = e.ImagePath
            }).ToList();

            return View(emps);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(CreateEmployeeVM employee)
        {
            if (ModelState.IsValid)
            {
                var image = Upload.UploadFile("Uploads", employee.Image);

                var emp = new Employee()
                {
                    Name = employee.Name,
                    Age = employee.Age,
                    ImagePath = image
                };
                db.Employees.Add(emp);
                db.SaveChanges();

                // Redirect to the GetAll action to reload the list properly
                return RedirectToAction("GetAll");
            }

            // Return the current view with the model to show validation errors
            return View();
        }

        public IActionResult Delete(int id)
        {
            var emp = db.Employees.Find(id);
            if (emp != null)
            {
                db.Employees.Remove(emp);
                db.SaveChanges();
            }
            return RedirectToAction("GetAll");
        }

        public IActionResult Edit(int id)
        {
            var emp = db.Employees.Find(id);
            if (emp == null)
            {
                ViewBag.ErrorMessage = "Employee not found :( ";
                return View();
            }
            var editEmp = new EditEmployeeVM()
            {
                Id = id,
                Name = emp.Name,
                Age = emp.Age,
                ImagePath = emp.ImagePath
            };

            return View(editEmp);
        }
        //public IActionResult SaveEdit(EditEmployeeVM newEmp)
        //{
        //    if(newEmp == null)
        //    {
        //        ViewBag.ErrorMessage = "Employee not found :( ";
        //        return Content("NOT Founddddd");

        //    }

        //    var oldEmp = db.Employees.Find
        //    if (oldEmp != null)
        //    {
        //        oldEmp.Name = newEmp.Name;
        //        oldEmp.Age = newEmp.Age;
        //        if (newEmp.Image != null)
        //        {
        //            var imagePath = Upload.UploadFile("Uploads", newEmp.Image);
        //            oldEmp.ImagePath = imagePath;
        //        }
        //        db.SaveChanges();
        //        return RedirectToAction("GetAll");
        //    }
        //    else
        //        return Content("NOT FOUND");


        //}






        // Task : Session and Cookies
        
        public IActionResult SetEmpSession(int id)
        {
            var emp = db.Employees.Find(id);
            var empSer = JsonSerializer.Serialize(emp);
            HttpContext.Session.SetString("Emp", empSer);

            return Content("Session is Set Successfully");

        }

        public IActionResult GetSession(string? key)
        {
            var emp = HttpContext.Session.GetString(key);
            var empo = JsonSerializer.Deserialize<Employee>(emp);
            return Content($"Name: {empo.Name}, Age: {empo.Age}, Salary: {empo.Salary}");
        }

        public IActionResult selectTheme()
        {
            return View();
        }

        public IActionResult SetTheme(string theme)
        {
            HttpContext.Response.Cookies.Append("theme", theme);
            return RedirectToAction("GetAll");
        }
    }
}
