using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC2.Helper;
using MVC2.Models.Database;
using MVC2.Models.Entities;
using MVC2.Models.ModelVM.EmployeeVM;
using System.Text.Json;

namespace MVC2.Controllers
{
    public class EmployeeController : Controller
    {

        private readonly AppDbContext db;
        private readonly UserManager<AppUser> userManager;
        private readonly SignInManager<AppUser> signInManager;
        public EmployeeController(AppDbContext db, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            this.db = db;
            this.userManager = userManager;
            this.signInManager = signInManager;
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

        [HttpGet]
        public IActionResult RegisterEmployee()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterEmployee(RegisterEmployeeVM employee)
        {
            if(!ModelState.IsValid)
            {
                return Content("Fucked upppp");
            }

            // Create a new AppUser instance and populate it with the data from the RegisterEmployeeVM
            AppUser newUser = new AppUser()
            {
                UserName = employee.userName,
                Email = employee.Email,
                PhoneNumber = employee.phoneNumber
            };

            // Use the UserManager to create the user with the specified password
            var identityResult = await userManager.CreateAsync(newUser, employee.Password);
            if(!identityResult.Succeeded)
            {
                foreach (var error in identityResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View("RegisterEmployee", employee);
            }

            // Sign in the user after successful registration and the false parameter
            // indicates that the authentication cookie should not persist across browser sessions
            await signInManager.SignInAsync(newUser, isPersistent: false);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string userName, string password)
        {
            // Implement your login logic here
            // For example, you can use the UserManager to find the user and check the password
            var user = userManager.FindByNameAsync(userName).Result;
            if (user != null)
            {
                var result = signInManager.PasswordSignInAsync(user, password, isPersistent: false, lockoutOnFailure: false).Result;
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
            }
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View();
        }
    }
}
