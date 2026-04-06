using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseManagement.Data;

namespace CourseManagement.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.StudentCount    = await _context.Students.CountAsync();
        ViewBag.CourseCount     = await _context.Courses.CountAsync();
        ViewBag.EnrollmentCount = await _context.Enrollments.CountAsync();
        ViewBag.RecordTypeCount = await _context.RecordTypes.CountAsync();
        return View();
    }
}
