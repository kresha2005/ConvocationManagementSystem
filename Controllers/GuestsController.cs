using ConvocationManagementSystem.Data;
using ConvocationManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConvocationManagementSystem.Controllers;

public class GuestsController : Controller
{
    private readonly ApplicationDbContext _db;
    public GuestsController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await _db.Guests.Include(x => x.Graduate).OrderBy(x => x.FullName).ToListAsync());

    public async Task<IActionResult> Create()
    {
        ViewBag.Graduates = await _db.Graduates.OrderBy(x => x.FullName).ToListAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guest model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Graduates = await _db.Graduates.OrderBy(x => x.FullName).ToListAsync();
            return View(model);
        }
        _db.Guests.Add(model); await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Guests.Include(x => x.Graduate).FirstOrDefaultAsync(x => x.Id == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.Guests.FindAsync(id);
        if (item != null) { _db.Guests.Remove(item); await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
