using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using System.Diagnostics;
using System.Linq;

namespace StudentManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;

            this.context = context;
        }

        public IActionResult Index()
        {
            //ViewBag.TotalStudents = context.Students.Count();
            ////ViewBag.TotalTeachers = context.Teachers.Count();
            ////ViewBag.TotalDepartments = context.Departments.Count();
            ////ViewBag.TotalCourses = context.Courses.Count();
            ////ViewBag.TotalAttendance = context.Attendances.Count();
            ////ViewBag.TotalFees = context.Fees.Count();
            ////ViewBag.TotalMarks = context.Marks.Count();
            ////ViewBag.TotalResults = context.Results.Count();


            ViewBag.TotalStudents = context.Students.Count();
            ViewBag.TotalTeachers = context.Teachers.Count();
            ViewBag.TotalCourses = context.Courses.Count();
            ViewBag.TotalDepartments = context.Departments.Count();
            ViewBag.TotalMarks = context.Marks.Count();
            ViewBag.TotalAttendance = context.Attendances.Count();
            ViewBag.TotalResults = context.Results.Count();
            ViewBag.TotalFees = context.Fees.Sum(x => x.Amount);

            ViewBag.RecentStudents = context.Students
                .Include(x => x.Department)
                .Include(x => x.Course)
                .OrderByDescending(x => x.StudentId)
                .Take(5)
                .ToList();

            ViewBag.RecentFees = context.Fees
                .Include(x => x.Student)
                .OrderByDescending(x => x.FeeId)
                .Take(5)
                .ToList();

            ViewBag.TodayAttendance = context.Attendances
                .Include(x => x.Student)
                .Where(x => x.Date.Date == DateTime.Today)
                .Take(5)
                .ToList();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
