using Microsoft.AspNetCore.Mvc;
using CourseManagement.Services;
using CourseManagement.ViewModels;

namespace CourseManagement.Controllers;

public class EnrollmentsController : Controller
{
    private readonly IEnrollmentService _enrollmentService;
    private const int PageSize = 15;

    public EnrollmentsController(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    // GET: /Enrollments
    public async Task<IActionResult> Index(string? search, string? statusFilter, int page = 1)
    {
        var vm = await _enrollmentService.GetAllAsync(search, statusFilter, page, PageSize);
        return View(vm);
    }

    // GET: /Enrollments/Create
    public async Task<IActionResult> Create()
    {
        var vm = new EnrollmentViewModel { EnrolledAt = DateTime.Today };
        await _enrollmentService.PopulateDropdownsAsync(vm);
        return View(vm);
    }

    // POST: /Enrollments/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EnrollmentViewModel vm)
    {
        if (await _enrollmentService.DuplicateExistsAsync(vm.StudentId, vm.CourseId))
            ModelState.AddModelError("", "This student is already enrolled in this course.");

        if (!ModelState.IsValid)
        {
            await _enrollmentService.PopulateDropdownsAsync(vm);
            return View(vm);
        }

        await _enrollmentService.CreateAsync(vm);
        TempData["Success"] = "Enrollment created successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Enrollments/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var vm = await _enrollmentService.GetByIdAsync(id);
        if (vm == null) return NotFound();

        await _enrollmentService.PopulateDropdownsAsync(vm);
        return View(vm);
    }

    // POST: /Enrollments/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EnrollmentViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        if (await _enrollmentService.DuplicateExistsAsync(vm.StudentId, vm.CourseId, vm.Id))
            ModelState.AddModelError("", "This student is already enrolled in this course.");

        if (!ModelState.IsValid)
        {
            await _enrollmentService.PopulateDropdownsAsync(vm);
            return View(vm);
        }

        var result = await _enrollmentService.UpdateAsync(vm);
        if (!result) return NotFound();

        TempData["Success"] = "Enrollment updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Enrollments/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var vm = await _enrollmentService.GetByIdAsync(id);
        if (vm == null) return NotFound();

        await _enrollmentService.PopulateDropdownsAsync(vm);
        return View(vm);
    }

    // POST: /Enrollments/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _enrollmentService.DeleteAsync(id);
        if (!result) return NotFound();

        TempData["Success"] = "Enrollment deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
