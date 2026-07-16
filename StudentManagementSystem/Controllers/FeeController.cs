using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    public class FeeController : Controller
    {
        private readonly ApplicationDbContext context;

        public FeeController(ApplicationDbContext context)
        {
            this.context = context;
        }
        [Authorize(Roles = "Admin,Student")]
        public async Task<IActionResult> Index()
        {
            var fees = await context.Fees.Include(f => f.Student).ToListAsync();
            return View(fees);
        }
        [Authorize(Roles = "Admin,Student")]
        public async Task<IActionResult> Details(int? id)
        {
            var fees = await context.Fees.Include(f => f.Student).FirstOrDefaultAsync(f => f.FeeId == id);
            if (fees == null)
            {
                return NotFound();
            }
            return View(fees);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.StudentId = new SelectList(context.Students, "StudentId", "FullName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Fee fee)
        {
            if (ModelState.IsValid)
            {
                context.Fees.Add(fee);
                await context.SaveChangesAsync();
                TempData["sucess"] = "fee sucessfully add...";
                return RedirectToAction("Index");
            }
            ViewBag.StudentId = new SelectList(context.Students, "StudentId", "FullName", fee.StudentId);
            return View(fee);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            var fee = await context.Fees.FindAsync(id);
            if (fee == null)
            {
                return NotFound();
            }
            ViewBag.StudentId = new SelectList(context.Students, "StudentId", "FullName", fee.StudentId);
            return View(fee);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Fee fee)
        {
            if (ModelState.IsValid)
            {
                context.Update(fee);
                await context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.StudentId = new SelectList(context.Students, "StudentId", "FullName", fee.StudentId);
            return View(fee);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            var fees = await context.Fees.Include(f => f.Student).FirstOrDefaultAsync(f => f.FeeId == id);
            if (fees == null)
            {
                return NotFound();
            }
            return View(fees);

        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var fee = await context.Fees.FindAsync(id);
            if (fee != null)
            {
                context.Fees.Remove(fee);
                await context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
