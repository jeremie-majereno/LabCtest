using Microsoft.AspNetCore.Mvc;
using CourseManagement.Services;
using CourseManagement.ViewModels;

namespace CourseManagement.Controllers;

public class StudentsController : Controller
{
    private readonly IStudentService _studentService;
    private const int PageSize = 10;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    // GET: /Students
    public async Task<IActionResult> Index(string? search, string? sortBy, int page = 1)
    {
        var vm = await _studentService.GetAllAsync(search, sortBy, page, PageSize);
        return View(vm);
    }

    // GET: /Students/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var vm = await _studentService.GetDetailsAsync(id);
        if (vm == null) return NotFound();
        return View(vm);
    }

    // GET: /Students/Create
    public IActionResult Create()
    {
        return View(new StudentViewModel { EnrolledAt = DateTime.Today });
    }

    // POST: /Students/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentViewModel vm)
    {
        if (await _studentService.EmailExistsAsync(vm.Email))
            ModelState.AddModelError(nameof(vm.Email), "This email is already registered.");

        if (!ModelState.IsValid) return View(vm);

        var id = await _studentService.CreateAsync(vm);
        TempData["Success"] = $"Student \"{vm.FirstName} {vm.LastName}\" was created successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET: /Students/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var vm = await _studentService.GetByIdAsync(id);
        if (vm == null) return NotFound();
        return View(vm);
    }

    // POST: /Students/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudentViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        if (await _studentService.EmailExistsAsync(vm.Email, vm.Id))
            ModelState.AddModelError(nameof(vm.Email), "This email is already in use by another student.");

        if (!ModelState.IsValid) return View(vm);

        var result = await _studentService.UpdateAsync(vm);
        if (!result) return NotFound();

        TempData["Success"] = "Student updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET: /Students/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var vm = await _studentService.GetDetailsAsync(id);
        if (vm == null) return NotFound();
        return View(vm);
    }

    // POST: /Students/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _studentService.DeleteAsync(id);
        if (!result) return NotFound();

        TempData["Success"] = "Student deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
