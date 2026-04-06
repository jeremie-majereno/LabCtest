using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseManagement.Data;
using CourseManagement.Models;
using CourseManagement.ViewModels;

namespace CourseManagement.Controllers;

public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    // ─── Record Types ──────────────────────────────────────────────────────────

    // GET: /Admin/RecordTypes
    public async Task<IActionResult> RecordTypes()
    {
        var types = await _context.RecordTypes
            .Include(rt => rt.Fields)
            .Include(rt => rt.Records)
            .OrderBy(rt => rt.Name)
            .ToListAsync();

        return View(types);
    }

    // GET: /Admin/RecordTypes/Create
    public IActionResult CreateRecordType()
    {
        return View(new RecordType());
    }

    // POST: /Admin/RecordTypes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRecordType(RecordType model)
    {
        if (!ModelState.IsValid) return View(model);

        model.CreatedAt = DateTime.UtcNow;
        _context.RecordTypes.Add(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Record type \"{model.Name}\" created successfully.";
        return RedirectToAction(nameof(RecordTypes));
    }

    // GET: /Admin/RecordTypes/Edit/5
    public async Task<IActionResult> EditRecordType(int id)
    {
        var rt = await _context.RecordTypes.FindAsync(id);
        if (rt == null) return NotFound();
        return View(rt);
    }

    // POST: /Admin/RecordTypes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditRecordType(int id, RecordType model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var rt = await _context.RecordTypes.FindAsync(id);
        if (rt == null) return NotFound();

        rt.Name        = model.Name;
        rt.Description = model.Description;

        await _context.SaveChangesAsync();
        TempData["Success"] = "Record type updated.";
        return RedirectToAction(nameof(RecordTypes));
    }

    // POST: /Admin/RecordTypes/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteRecordType(int id)
    {
        var rt = await _context.RecordTypes
            .Include(r => r.Records)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rt == null) return NotFound();

        if (rt.Records.Any())
        {
            TempData["Error"] = $"Cannot delete \"{rt.Name}\" — it has {rt.Records.Count} existing records.";
            return RedirectToAction(nameof(RecordTypes));
        }

        _context.RecordTypes.Remove(rt);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Record type \"{rt.Name}\" deleted.";
        return RedirectToAction(nameof(RecordTypes));
    }

    // ─── Fields ────────────────────────────────────────────────────────────────

    // GET: /Admin/RecordTypes/5/Fields
    public async Task<IActionResult> ManageFields(int id)
    {
        var rt = await _context.RecordTypes
            .Include(r => r.Fields.OrderBy(f => f.DisplayOrder))
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rt == null) return NotFound();

        ViewBag.NewField = new RecordTypeFieldViewModel { RecordTypeId = id };
        return View(rt);
    }

    // POST: /Admin/RecordTypes/5/Fields/Add
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddField(RecordTypeFieldViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please fill in all required field information.";
            return RedirectToAction(nameof(ManageFields), new { id = vm.RecordTypeId });
        }

        var field = new RecordTypeField
        {
            RecordTypeId  = vm.RecordTypeId,
            FieldName     = vm.FieldName,
            FieldDataType = vm.FieldDataType,
            IsRequired    = vm.IsRequired,
            DisplayOrder  = vm.DisplayOrder
        };

        _context.RecordTypeFields.Add(field);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Field \"{vm.FieldName}\" added.";
        return RedirectToAction(nameof(ManageFields), new { id = vm.RecordTypeId });
    }

    // POST: /Admin/Fields/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditField(RecordTypeFieldViewModel vm)
    {
        var field = await _context.RecordTypeFields.FindAsync(vm.Id);
        if (field == null) return NotFound();

        field.FieldName     = vm.FieldName;
        field.FieldDataType = vm.FieldDataType;
        field.IsRequired    = vm.IsRequired;
        field.DisplayOrder  = vm.DisplayOrder;

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Field \"{field.FieldName}\" updated.";
        return RedirectToAction(nameof(ManageFields), new { id = field.RecordTypeId });
    }

    // POST: /Admin/Fields/Delete
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteField(int fieldId, int recordTypeId)
    {
        var field = await _context.RecordTypeFields
            .Include(f => f.Values)
            .FirstOrDefaultAsync(f => f.Id == fieldId);

        if (field == null) return NotFound();

        _context.RecordFieldValues.RemoveRange(field.Values);
        _context.RecordTypeFields.Remove(field);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Field \"{field.FieldName}\" deleted.";
        return RedirectToAction(nameof(ManageFields), new { id = recordTypeId });
    }
}
