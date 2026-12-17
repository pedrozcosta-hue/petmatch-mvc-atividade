using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using petmatch_mvc.Data;
using petmatch_mvc.Models;

namespace petmatch_mvc.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly PetMatchContext _db;
    public AdminController(PetMatchContext db) => _db = db;
    public async Task<IActionResult> Index() => View(new AdminResumo { Usuarios = await _db.Usuario.CountAsync(), Animais = await _db.Animal.CountAsync() });
    public async Task<IActionResult> Usuarios(string? busca) { ViewBag.Busca = busca; var q = _db.Usuario.AsNoTracking(); if (!string.IsNullOrWhiteSpace(busca)) q = q.Where(u => u.Nome.Contains(busca) || u.Email.Contains(busca)); return View(await q.OrderBy(u => u.Nome).ToListAsync()); }
    public async Task<IActionResult> EditarUsuario(int id) { var u = await _db.Usuario.FindAsync(id); return u == null ? NotFound() : View(u); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarUsuario(int id, [Bind("IdUsuario,Nome,Email,TipoUsuario,Status")] Usuario model)
    {
        var u = await _db.Usuario.FindAsync(id); if (u == null) return NotFound();
        if (await _db.Usuario.AnyAsync(x => x.Email == model.Email && x.IdUsuario != id)) ModelState.AddModelError(nameof(model.Email), "Este e-mail já está em uso.");
        if (model.TipoUsuario != "Admin" && model.TipoUsuario != "Usuario") ModelState.AddModelError(nameof(model.TipoUsuario), "Tipo de conta inválido.");
        if (!ModelState.IsValid) return View(model);
        u.Nome = model.Nome.Trim(); u.Email = model.Email.Trim().ToLowerInvariant(); u.TipoUsuario = model.TipoUsuario; u.Status = model.Status;
        await _db.SaveChangesAsync(); TempData["Sucesso"] = "Usuário atualizado."; return RedirectToAction(nameof(Usuarios));
    }
    public async Task<IActionResult> Animais(string? busca) { ViewBag.Busca = busca; var q = _db.Animal.AsNoTracking(); if (!string.IsNullOrWhiteSpace(busca)) q = q.Where(a => a.Nome.Contains(busca) || (a.Raca != null && a.Raca.Contains(busca)) || a.Especie.Contains(busca)); return View(await q.OrderBy(a => a.Nome).ToListAsync()); }
    public async Task<IActionResult> EditarAnimal(int id) { var a = await _db.Animal.FindAsync(id); return a == null ? NotFound() : View(a); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarAnimal(int id, [Bind("IdAnimal,Nome,Especie,Idade,Raca,Cidade,ImagemUrl,Disponivel")] Animal model)
    {
        if (id != model.IdAnimal) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        _db.Update(model); await _db.SaveChangesAsync(); TempData["Sucesso"] = "Animal atualizado."; return RedirectToAction(nameof(Animais));
    }
}
public class AdminResumo { public int Usuarios { get; set; } public int Animais { get; set; } }
