using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext context;
        public CourseController(ApplicationDbContext context)
        {
            this.context = context;
        }
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Index()
        {
            var courses = await context.Courses.Include(c => c.Department).ToListAsync();
            return View(courses);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(context.Departments,
                "DepartmentId", "DepartmentName");

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Course course)
        {
            if (ModelState.IsValid)
            {
                context.Courses.Add(course);
                await context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            ViewBag.Departments = new SelectList(context.Departments,
                "DepartmentId", "DepartmentName", course.DepartmentId);

            return View(course);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            var course = await context.Courses.FindAsync(id);

            if (course == null)
            {
                return NotFound();
            }
            ViewBag.Departments = new SelectList(context.Departments,
               "DepartmentId", "DepartmentName", course.DepartmentId);

            return View(course);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Course course)
        {
            if (id != course.CourseId)
                return NotFound();

            if (ModelState.IsValid)
            {
                context.Update(course);
                await context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            ViewBag.Departments = new SelectList(context.Departments,
                "DepartmentId", "DepartmentName", course.DepartmentId);

            return View(course);
        }

        [Authorize(Roles = "Admin,Teacher,Student")]
        public async Task<IActionResult> Details(int id)
        {
            var course = await context.Courses
                .Include(c => c.Department)
                .FirstOrDefaultAsync(x => x.CourseId == id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            var course = await context.Courses
                .Include(c => c.Department)
                .FirstOrDefaultAsync(x => x.CourseId == id);

            if (course == null)
                return NotFound();

            return View(course);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await context.Courses.FindAsync(id);

            if (course != null)
            {
                context.Courses.Remove(course);
                await context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
