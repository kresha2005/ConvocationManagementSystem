using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConvocationManagementSystem.Data;

namespace ConvocationManagementSystem.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Graduates = await _db.Graduates.CountAsync();
        ViewBag.Events = await _db.ConvocationEvents.CountAsync();
        ViewBag.Guests = await _db.Guests.CountAsync();
        ViewBag.Registrations = await _db.Registrations.CountAsync();
        return View();
    }
}
