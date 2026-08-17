using ConvocationManagementSystem.Data;
using ConvocationManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConvocationManagementSystem.Controllers;

public class RegistrationsController : Controller
{
    private readonly ApplicationDbContext _db;
    public RegistrationsController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await _db.Registrations.Include(x => x.Graduate).Include(x => x.ConvocationEvent)
            .OrderByDescending(x => x.RegisteredOn).ToListAsync());

    public async Task<IActionResult> Create()
    {
        ViewBag.Graduates = await _db.Graduates.OrderBy(x => x.FullName).ToListAsync();
        ViewBag.Events = await _db.ConvocationEvents.OrderBy(x => x.EventDate).ToListAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Registration model)
    {
        if (ModelState.IsValid)
        {
            if (await _db.Registrations.AnyAsync(x => x.GraduateId == model.GraduateId && x.ConvocationEventId == model.ConvocationEventId))
                ModelState.AddModelError("", "This graduate is already registered for this event.");
            else
            {
                _db.Registrations.Add(model); await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
        }
        ViewBag.Graduates = await _db.Graduates.OrderBy(x => x.FullName).ToListAsync();
        ViewBag.Events = await _db.ConvocationEvents.OrderBy(x => x.EventDate).ToListAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var item = await _db.Registrations.FindAsync(id);
        if (item == null) return NotFound();
        item.Status = "Approved";
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var item = await _db.Registrations.FindAsync(id);
        if (item == null) return NotFound();
        item.Status = "Rejected";
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
