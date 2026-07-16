using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    public class AttendanceController : Controller
    {
        private readonly ApplicationDbContext context;
        public AttendanceController(ApplicationDbContext context)
        {
            this.context = context;
        }
        [Authorize(Roles = "Admin,Teacher,Student")]
        public async Task<IActionResult> Index()
        {
            var attendance = await context.Attendances.Include(s => s.Student).ToListAsync();
            return View(attendance);
        }
        [HttpGet]
        [Authorize(Roles = "Admin,Teacher,")]
        public async Task<IActionResult> Create()
        {
            ViewBag.StudentId = new SelectList(context.Students, "StudentId", "FullName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Attendance attendance)
        {
            if (ModelState.IsValid)
            {
                context.Attendances.Add(attendance);
                await context.SaveChangesAsync();
                TempData["sucess"] = "Attendance sucessfully add...";
                return RedirectToAction("Index");
            }
            ViewBag.StudentId = new SelectList(context.Students, "StudentId", "FullName", attendance.StudentId);
            return View(attendance);
        }
        [Authorize(Roles = "Admin,Teacher,Student")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();

            }
            var attendance = await context.Attendances.Include(s => s.Student).FirstOrDefaultAsync(a => a.AttendanceId == id);
            if (attendance == null)
            {
                return NotFound();
            }
            return View(attendance);
        }
        [HttpGet]
        [Authorize(Roles = "Admin,Teacher,")]
        public async Task<IActionResult> Edit(int? id)
        {
            var attendance = await context.Attendances.FindAsync(id);

            if (attendance == null)
            {
                return NotFound();
            }
            ViewBag.StudentId = new SelectList(context.Students, "StudentId", "FullName", attendance.StudentId);
            return View(attendance);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Attendance attendance)
        {
            if (id != attendance.AttendanceId)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                context.Update(attendance);
                await context.SaveChangesAsync();
                TempData["sucess"] = "Attendance sucessfully Edit..";
                return RedirectToAction("Index");
            }
            ViewBag.StudentId = new SelectList(context.Students, "StudentId", "FullName", attendance.StudentId);
            return View(attendance);
        }
        [HttpGet]
        [Authorize(Roles = "Admin,Teacher,")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var attendance = await context.Attendances.Include(s => s.Student).FirstOrDefaultAsync(a => a.AttendanceId == id);
            if (attendance == null)
            {
                return NotFound();
            }
            return View(attendance);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var attendance = await context.Attendances.FindAsync(id);
            if (attendance != null)
            {
                context.Attendances.Remove(attendance);
                await context.SaveChangesAsync();

            }
            return RedirectToAction("Index");
        }
    }
}
