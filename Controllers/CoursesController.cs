using Microsoft.AspNetCore.Mvc;
using CourseManagement.Services;
using CourseManagement.ViewModels;

namespace CourseManagement.Controllers;

public class CoursesController : Controller
{
    private readonly ICourseService _courseService;
    private const int PageSize = 10;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    // GET: /Courses
    public async Task<IActionResult> Index(string? search, string? sortBy, bool? activeOnly, int page = 1)
    {
        var vm = await _courseService.GetAllAsync(search, sortBy, activeOnly, page, PageSize);
        return View(vm);
    }

    // GET: /Courses/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var vm = await _courseService.GetDetailsAsync(id);
        if (vm == null) return NotFound();
        return View(vm);
    }

    // GET: /Courses/Create
    public IActionResult Create()
    {
        return View(new CourseViewModel());
    }

    // POST: /Courses/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseViewModel vm)
    {
        if (await _courseService.CodeExistsAsync(vm.Code))
            ModelState.AddModelError(nameof(vm.Code), "This course code is already taken.");

        if (vm.EndDate.HasValue && vm.StartDate.HasValue && vm.EndDate < vm.StartDate)
            ModelState.AddModelError(nameof(vm.EndDate), "End date cannot be before start date.");

        if (!ModelState.IsValid) return View(vm);

        var id = await _courseService.CreateAsync(vm);
        TempData["Success"] = $"Course \"{vm.Title}\" was created successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET: /Courses/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var vm = await _courseService.GetByIdAsync(id);
        if (vm == null) return NotFound();
        return View(vm);
    }

    // POST: /Courses/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CourseViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        if (await _courseService.CodeExistsAsync(vm.Code, vm.Id))
            ModelState.AddModelError(nameof(vm.Code), "This course code is already in use.");

        if (vm.EndDate.HasValue && vm.StartDate.HasValue && vm.EndDate < vm.StartDate)
            ModelState.AddModelError(nameof(vm.EndDate), "End date cannot be before start date.");

        if (!ModelState.IsValid) return View(vm);

        var result = await _courseService.UpdateAsync(vm);
        if (!result) return NotFound();

        TempData["Success"] = "Course updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET: /Courses/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var vm = await _courseService.GetDetailsAsync(id);
        if (vm == null) return NotFound();
        return View(vm);
    }

    // POST: /Courses/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _courseService.DeleteAsync(id);
        if (!result) return NotFound();

        TempData["Success"] = "Course deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
