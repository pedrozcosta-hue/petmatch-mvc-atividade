using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using petmatch_mvc.Data;
using petmatch_mvc.Models;

namespace petmatch_mvc.Controllers;
public class HomeController : Controller
{
    private readonly PetMatchContext _db;
    public HomeController(PetMatchContext db) => _db = db;
    public async Task<IActionResult> Index() => View(await _db.Animal.Where(a => a.Disponivel).OrderByDescending(a => a.IdAnimal).Take(4).ToListAsync());
    public IActionResult Privacy() => View();
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
