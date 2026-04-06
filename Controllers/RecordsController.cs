using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;
using CourseManagement.Data;
using CourseManagement.Models;
using CourseManagement.ViewModels;

namespace CourseManagement.Controllers;

public class RecordsController : Controller
{
    private readonly ApplicationDbContext _context;

    public RecordsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Records  — hub page listing all record types
    public async Task<IActionResult> Index()
    {
        var types = await _context.RecordTypes
            .Include(rt => rt.Records)
            .Include(rt => rt.Fields)
            .OrderBy(rt => rt.Name)
            .ToListAsync();

        return View(types);
    }

    // GET: /Records/List/5  — all records of a given type
    public async Task<IActionResult> List(int id)
    {
        var rt = await _context.RecordTypes
            .Include(r => r.Fields.OrderBy(f => f.DisplayOrder))
            .Include(r => r.Records)
                .ThenInclude(rec => rec.FieldValues)
                    .ThenInclude(fv => fv.RecordTypeField)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rt == null) return NotFound();
        return View(rt);
    }

    // GET: /Records/Create/5  — form generated from RecordTypeFields
    public async Task<IActionResult> Create(int id)
    {
        var rt = await _context.RecordTypes
            .Include(r => r.Fields.OrderBy(f => f.DisplayOrder))
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rt == null) return NotFound();

        var vm = new DynamicRecordViewModel
        {
            RecordTypeId   = id,
            RecordTypeName = rt.Name,
            FieldValues    = rt.Fields.Select(f => new FieldValueViewModel
            {
                FieldId       = f.Id,
                FieldName     = f.FieldName,
                FieldDataType = f.FieldDataType,
                IsRequired    = f.IsRequired,
                DisplayOrder  = f.DisplayOrder
            }).ToList()
        };

        return View(vm);
    }

    // POST: /Records/Create/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DynamicRecordViewModel vm)
    {
        // Validate required fields manually
        foreach (var fv in vm.FieldValues.Where(f => f.IsRequired))
        {
            if (string.IsNullOrWhiteSpace(fv.Value))
                ModelState.AddModelError("", $"\"{fv.FieldName}\" is required.");
        }

        if (!ModelState.IsValid) return View(vm);

        var record = new Record
        {
            RecordTypeId = vm.RecordTypeId,
            CreatedAt    = DateTime.UtcNow,
            FieldValues  = vm.FieldValues.Select(fv => new RecordFieldValue
            {
                RecordTypeFieldId = fv.FieldId,
                Value             = fv.Value
            }).ToList()
        };

        _context.Records.Add(record);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"New {vm.RecordTypeName} record created.";
        return RedirectToAction(nameof(List), new { id = vm.RecordTypeId });
    }

    // GET: /Records/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var record = await _context.Records
            .Include(r => r.RecordType)
            .Include(r => r.FieldValues)
                .ThenInclude(fv => fv.RecordTypeField)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null) return NotFound();

        var vm = BuildViewModel(record);
        return View(vm);
    }

    // GET: /Records/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var record = await _context.Records
            .Include(r => r.RecordType)
                .ThenInclude(rt => rt.Fields.OrderBy(f => f.DisplayOrder))
            .Include(r => r.FieldValues)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null) return NotFound();

        var vm = new DynamicRecordViewModel
        {
            RecordId       = record.Id,
            RecordTypeId   = record.RecordTypeId,
            RecordTypeName = record.RecordType.Name,
            CreatedAt      = record.CreatedAt,
            FieldValues    = record.RecordType.Fields.Select(f => new FieldValueViewModel
            {
                FieldId       = f.Id,
                FieldName     = f.FieldName,
                FieldDataType = f.FieldDataType,
                IsRequired    = f.IsRequired,
                DisplayOrder  = f.DisplayOrder,
                Value         = record.FieldValues
                    .FirstOrDefault(fv => fv.RecordTypeFieldId == f.Id)?.Value
            }).ToList()
        };

        return View(vm);
    }

    // POST: /Records/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DynamicRecordViewModel vm)
    {
        if (id != vm.RecordId) return BadRequest();

        foreach (var fv in vm.FieldValues.Where(f => f.IsRequired))
        {
            if (string.IsNullOrWhiteSpace(fv.Value))
                ModelState.AddModelError("", $"\"{fv.FieldName}\" is required.");
        }

        if (!ModelState.IsValid) return View(vm);

        var record = await _context.Records
            .Include(r => r.FieldValues)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null) return NotFound();

        record.UpdatedAt = DateTime.UtcNow;

        foreach (var fv in vm.FieldValues)
        {
            var existing = record.FieldValues
                .FirstOrDefault(v => v.RecordTypeFieldId == fv.FieldId);

            if (existing != null)
                existing.Value = fv.Value;
            else
                record.FieldValues.Add(new RecordFieldValue
                {
                    RecordId          = id,
                    RecordTypeFieldId = fv.FieldId,
                    Value             = fv.Value
                });
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = "Record updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET: /Records/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var record = await _context.Records
            .Include(r => r.RecordType)
            .Include(r => r.FieldValues)
                .ThenInclude(fv => fv.RecordTypeField)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null) return NotFound();
        return View(BuildViewModel(record));
    }

    // POST: /Records/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var record = await _context.Records
            .Include(r => r.FieldValues)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null) return NotFound();

        var typeId = record.RecordTypeId;
        _context.RecordFieldValues.RemoveRange(record.FieldValues);
        _context.Records.Remove(record);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Record deleted.";
        return RedirectToAction(nameof(List), new { id = typeId });
    }

    // ─── Stage 5: Exports ──────────────────────────────────────────────────────

    // GET: /Records/ExportJson/5
    public async Task<IActionResult> ExportJson(int id)
    {
        var rt = await _context.RecordTypes
            .Include(r => r.Fields)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rt == null) return NotFound();

        var records = await _context.Records
            .Include(r => r.FieldValues)
                .ThenInclude(fv => fv.RecordTypeField)
            .Where(r => r.RecordTypeId == id)
            .ToListAsync();

        var data = records.Select(r => new
        {
            id        = r.Id,
            createdAt = r.CreatedAt,
            updatedAt = r.UpdatedAt,
            fields    = r.FieldValues.ToDictionary(
                fv => fv.RecordTypeField.FieldName,
                fv => (object?)(fv.Value ?? ""))
        });

        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        return File(Encoding.UTF8.GetBytes(json),
            "application/json",
            $"{rt.Name.ToLower().Replace(" ", "_")}_export.json");
    }

    // GET: /Records/ExportCsv/5
    public async Task<IActionResult> ExportCsv(int id)
    {
        var rt = await _context.RecordTypes
            .Include(r => r.Fields.OrderBy(f => f.DisplayOrder))
            .FirstOrDefaultAsync(r => r.Id == id);

        if (rt == null) return NotFound();

        var records = await _context.Records
            .Include(r => r.FieldValues)
            .Where(r => r.RecordTypeId == id)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync();

        var sb = new StringBuilder();

        // Header row
        var headers = new List<string> { "ID", "CreatedAt" };
        headers.AddRange(rt.Fields.Select(f => $"\"{f.FieldName}\""));
        sb.AppendLine(string.Join(",", headers));

        // Data rows
        foreach (var record in records)
        {
            var row = new List<string>
            {
                record.Id.ToString(),
                record.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss")
            };

            foreach (var field in rt.Fields)
            {
                var val = record.FieldValues
                    .FirstOrDefault(fv => fv.RecordTypeFieldId == field.Id)?.Value ?? "";
                row.Add($"\"{val.Replace("\"", "\"\"")}\"");
            }

            sb.AppendLine(string.Join(",", row));
        }

        return File(Encoding.UTF8.GetBytes(sb.ToString()),
            "text/csv",
            $"{rt.Name.ToLower().Replace(" ", "_")}_export.csv");
    }

    // ─── Private Helpers ───────────────────────────────────────────────────────

    private static DynamicRecordViewModel BuildViewModel(Record record)
    {
        return new DynamicRecordViewModel
        {
            RecordId       = record.Id,
            RecordTypeId   = record.RecordTypeId,
            RecordTypeName = record.RecordType.Name,
            CreatedAt      = record.CreatedAt,
            FieldValues    = record.FieldValues
                .OrderBy(fv => fv.RecordTypeField.DisplayOrder)
                .Select(fv => new FieldValueViewModel
                {
                    FieldId       = fv.RecordTypeFieldId,
                    FieldName     = fv.RecordTypeField.FieldName,
                    FieldDataType = fv.RecordTypeField.FieldDataType,
                    IsRequired    = fv.RecordTypeField.IsRequired,
                    Value         = fv.Value
                }).ToList()
        };
    }
}
