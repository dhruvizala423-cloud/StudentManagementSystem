using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    public class TeacherController : Controller
    {
        private readonly ApplicationDbContext context;

        public TeacherController(ApplicationDbContext context)
        {
            this.context = context;
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var teacher = await context.Teachers.ToListAsync();
            return View(teacher);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Teacher teacher)
        {
            if (ModelState.IsValid)
            {
                context.Teachers.Add(teacher);
                await context.SaveChangesAsync();
                TempData["sucess"] = "Teachars Data Sucessfully add....";
                return RedirectToAction("Index");

            }
            return View(teacher);

        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            var teacher = await context.Teachers.FindAsync(id);

            if (teacher == null)
            {
                return NotFound();
            }


            return View(teacher);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Teacher teacher)
        {

            if (id != teacher.TeacherId)
                return NotFound();

            if (ModelState.IsValid)
            {
                context.Update(teacher);
                await context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            return View(teacher);
        }

        [HttpGet]
       
        public async Task<IActionResult> Details(int id)
        {
            var teachar = await context.Teachers.FirstOrDefaultAsync(x => x.TeacherId == id);

            if (teachar == null)
                return NotFound();

            return View(teachar);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            var teacher = await context.Teachers.FindAsync(id);

            if (teacher == null)
            {
                return NotFound();
            }


            return View(teacher);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var teacher = await context.Teachers.FindAsync(id);

            if (teacher != null)
            {
                context.Teachers.Remove(teacher);
                await context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
