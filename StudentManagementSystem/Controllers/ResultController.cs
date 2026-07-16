using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [Authorize(Roles = "Admin,Teacher,Student")]
    public class ResultController : Controller
    {
        private readonly ApplicationDbContext context;

        public ResultController(ApplicationDbContext context)
        {
            this.context = context;
        }
        [Authorize(Roles = "Admin,Teacher,Student")]
        public async Task<IActionResult> Index()
        {
            var result = await context.Results
                .Include(r => r.Student)
                .Include(r => r.Course)
                .Include(r => r.Marks).ToListAsync();

            return View(result);
        }

        // GET
        [HttpGet]
        [Authorize(Roles = "Admin,Teacher,")]
        public IActionResult Create()
        {
            ViewBag.StudentId = new SelectList(context.Students, "StudentId", "FullName");
            ViewBag.CourseId = new SelectList(context.Courses, "CourseId", "CourseName");
            ViewBag.MarksId = new SelectList(context.Marks, "MarksId", "Exam");

            return View();
        }

        // POST
        [HttpPost]
        [Authorize(Roles = "Admin,Teacher,")]
        public async Task<IActionResult> Create(Result result)
        {
            if (ModelState.IsValid)
            {
                context.Results.Add(result);

                await context.SaveChangesAsync();

                return RedirectToAction("Index");
            }


            ViewBag.StudentId = new SelectList(
                context.Students,
                "StudentId",
                "FullName",
                result.StudentId
            );

            ViewBag.CourseId = new SelectList(
                context.Courses,
                "CourseId",
                "CourseName",
                result.CourseId
            );

            ViewBag.MarksId = new SelectList(
                context.Marks,
                "MarksId",
                "Exam",
                result.MarksId
            );

            return View(result);
        }

        // Edit
        [HttpGet]
        [Authorize(Roles = "Admin,Teacher,")]
        public async Task<IActionResult> Edit(int? id)
        {
            var result = await context.Results.FindAsync(id);

            if (result == null)
                return NotFound();

            ViewBag.StudentId = new SelectList(context.Students, "StudentId", "FullName", result.StudentId);
            ViewBag.CourseId = new SelectList(context.Courses, "CourseId", "CourseName", result.CourseId);
            ViewBag.MarksId = new SelectList(context.Marks, "MarksId", "Exam", result.MarksId);

            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Result result)
        {
            if (id != result.ResultId)
                return NotFound();

            if (ModelState.IsValid)
            {
                context.Update(result);
                await context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(result);
        }

        // Details
        [Authorize(Roles = "Admin,Teacher,Student")]
        public async Task<IActionResult> Details(int id)
        {
            var result = await context.Results
                .Include(r => r.Student)
                .Include(r => r.Course)
                .Include(r => r.Marks)
                .FirstOrDefaultAsync(x => x.ResultId == id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        // Delete
        [HttpGet]
        [Authorize(Roles = "Admin,Teacher,")]
        public async Task<IActionResult> Delete(int? id)
        {
            var result = await context.Results
                .Include(r => r.Student)
                .Include(r => r.Course)
                .Include(r => r.Marks)
                .FirstOrDefaultAsync(x => x.ResultId == id);

            if (result == null)
                return NotFound();

            return View(result);
        }

        [HttpPost]

        public async Task<IActionResult> Delete(int id)
        {

            var marks = await context.Marks.FindAsync(id);
            if (marks != null)
            {
                context.Marks.Remove(marks);
                await context.SaveChangesAsync();

            }

            return RedirectToAction("Index");
        }
    }
}
