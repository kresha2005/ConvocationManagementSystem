using ConvocationManagementSystem.Data;
using ConvocationManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConvocationManagementSystem.Controllers;

public class GraduatesController : Controller
{
    private readonly ApplicationDbContext _db;
    public GraduatesController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search)
    {
        var q = _db.Graduates.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(x => x.FullName.Contains(search) || x.StudentNumber.Contains(search) || x.Program.Contains(search));
        ViewBag.Search = search;
        return View(await q.OrderBy(x => x.FullName).ToListAsync());
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Graduate model)
    {
        if (!ModelState.IsValid) return View(model);
        _db.Graduates.Add(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Graduates.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Graduate model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);
        _db.Update(model);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Graduates.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.Graduates.FindAsync(id);
        if (item != null) { _db.Graduates.Remove(item); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
