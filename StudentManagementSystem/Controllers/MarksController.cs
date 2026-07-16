using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [Authorize(Roles = "Admin,Teacher,Student")]
    public class MarksController : Controller
    {
        private readonly ApplicationDbContext context;

        public MarksController(ApplicationDbContext context)
        {
            this.context = context;
        }
        [Authorize(Roles = "Admin,Teacher,Student")]
        public async Task<IActionResult> Index()
        {
            var mark = await context.Marks.Include(m => m.Student).ToListAsync();
            return View(mark);
        }
        [HttpGet]
        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Create()
        {
            ViewBag.StudentId = new SelectList(context.Students, "StudentId", "FullName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Marks marks)
        {
            if (ModelState.IsValid)
            {
                context.Marks.Add(marks);
                await context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.StudentId = new SelectList(context.Students, "StudentId", "FullName", marks.StudentId);
            return View(marks);
        }
        [HttpGet]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Edit(int? id)
        {
            var marks = await context.Marks.FindAsync(id);
            if (marks == null)
            {
                return NotFound();
            }
            ViewBag.StudentId = new SelectList(context.Students, "StudentId", "FullName", marks.StudentId);
            return View(marks);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Marks marks)
        {
            if (ModelState.IsValid)
            {
                context.Update(marks);
                await context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.StudentId = new SelectList(context.Students, "StudentId", "FullName", marks.StudentId);
            return View(marks);
        }
        [HttpGet]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Delete(int? id)
        {
            var marks = await context.Marks.Include(m => m.Student).FirstOrDefaultAsync(m => m.MarksId == id);
            if (marks == null)
            {
                return NotFound();
            }
            return View(marks);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var marks = await context.Marks.FindAsync(id);
            context.Marks.Remove(marks);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        [Authorize(Roles = "Admin,Teacher,Student")]
        public async Task<IActionResult> Details(int id)
        {
            var marks = await context.Marks.Include(m => m.Student).FirstOrDefaultAsync(m => m.MarksId == id);
            if (marks == null)
            {
                return NotFound();
            }
            return View(marks);
        }
    }
}
