using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [Authorize(Roles = "Admin,Teacher,Student")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext context;
        public StudentController(ApplicationDbContext context)
        {
            this.context = context;
        }
        [Authorize(Roles = "Admin,Teacher,Student")]
        public async Task<IActionResult> Index()
        {
            var student = await context.Students.Include(d => d.Department).Include(c => c.Course).ToListAsync();
            return View(student);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.DepartmentId = new SelectList(context.Departments, "DepartmentId", "DepartmentName");
            ViewBag.CourseId = new SelectList(context.Courses, "CourseId", "CourseName");
            

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            if (ModelState.IsValid)
            {
                context.Add(student);
                await context.SaveChangesAsync();
                TempData["sucess"] = "Student add sucessfully...";
                return RedirectToAction("Index");

            }
            ViewBag.DepartmentId = new SelectList(context.Departments, "DepartmentId", "DepartmentName");
            ViewBag.CourseId = new SelectList(context.Courses, "CourseId", "CourseName");

            return View(student);
        }
        [HttpGet]
        [Authorize(Roles = "Admin,Teacher,Student")]
        public async Task<IActionResult> Details(int? id)
        {

            var student = await context.Students.Include(d => d.Department).Include(c => c.Course).FirstOrDefaultAsync(x => x.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var student = await context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            ViewBag.DepartmentId = new SelectList(context.Departments, "DepartmentId", "DepartmentName", student.DepartmentId);
            ViewBag.CourseId = new SelectList(context.Courses, "CourseId", "CourseName", student.CourseId);
            return View(student);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Student student)
        {
            if (id != student.StudentId)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                context.Update(student);
                await context.SaveChangesAsync();
                TempData["sucess"] = "Student add sucessfully...";
                return RedirectToAction("Index");
            }
            return View(student);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            var student = await context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            ViewBag.DepartmentId = new SelectList(context.Departments, "DepartmentId", "DepartmentName", student.DepartmentId);
            ViewBag.CourseId = new SelectList(context.Courses, "CourseId", "CourseName", student.CourseId);
            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await context.Students.FindAsync(id);
            if (student != null)
            {
                context.Students.Remove(student);
                await context.SaveChangesAsync();
                TempData["sucess"] = "Student Deleted Sucessfully..";
            }

            return RedirectToAction("Index");


        }
    }
}

