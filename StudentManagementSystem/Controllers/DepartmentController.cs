using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext context;
        public DepartmentController(ApplicationDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            var department = context.Departments.ToList();
            return View(department);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Department department)
        {
            if (ModelState.IsValid)
            {
                var depar = context.Departments.Add(department);
                await context.SaveChangesAsync();
                TempData["Sucess"] = "Department Added Sucessfully..";
                return RedirectToAction("Index");
            }

            return View(department);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? Id)
        {
            var department = await context.Departments.FindAsync(Id);
            if (department == null)
            {
                return NotFound();
            }
            return View(department);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Department department)
        {
            if (id != department.DepartmentId)
                return NotFound();

            if (ModelState.IsValid)
            {
                context.Update(department);
                await context.SaveChangesAsync();

                return RedirectToAction("index");
            }

            return View(department);
        }
        
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int id)
        {
            var department = await context.Departments.FirstOrDefaultAsync(x => x.DepartmentId == id);

            if (department == null)
                return NotFound();

            return View(department);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            var department = await context.Departments.FirstOrDefaultAsync(x => x.DepartmentId == id);

            if (department == null)
                return NotFound();

            return View(department);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var department = await context.Departments.FindAsync(id);

            if (department != null)
            {
                context.Departments.Remove(department);
                await context.SaveChangesAsync();
                TempData["Sucess"] = "Department Deleted Sucessfully..";
                return RedirectToAction("Index");

            }
            return View(department);

        }
    }
}
