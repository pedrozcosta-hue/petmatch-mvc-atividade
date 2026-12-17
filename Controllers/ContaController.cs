using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using petmatch_mvc.Data;
using petmatch_mvc.Models;
using petmatch_mvc.ViewModels;

namespace petmatch_mvc.Controllers;

public class ContaController : Controller
{
    private readonly PetMatchContext _db;
    private readonly IPasswordHasher<Usuario> _hasher;
    public ContaController(PetMatchContext db, IPasswordHasher<Usuario> hasher) { _db = db; _hasher = hasher; }

    [HttpGet] public IActionResult Cadastro() => User.Identity?.IsAuthenticated == true ? RedirectToAction("Index", "Home") : View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastro(CadastroViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var email = model.Email.Trim().ToLowerInvariant();
        if (await _db.Usuario.AnyAsync(u => u.Email == email))
        {
            ModelState.AddModelError(nameof(model.Email), "Este e-mail já está cadastrado.");
            return View(model);
        }
        var usuario = new Usuario { Nome = model.Nome.Trim(), Email = email, TipoUsuario = "Usuario", Status = true };
        usuario.Senha = _hasher.HashPassword(usuario, model.Senha);
        _db.Usuario.Add(usuario);
        await _db.SaveChangesAsync();
        TempData["Sucesso"] = "Cadastro realizado! Faça login para continuar.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet] public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return User.Identity?.IsAuthenticated == true ? RedirectToAction("Index", "Home") : View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return View(model);
        var usuario = await _db.Usuario.FirstOrDefaultAsync(u => u.Email == model.Email.Trim().ToLowerInvariant());
        if (usuario == null || !usuario.Status || _hasher.VerifyHashedPassword(usuario, usuario.Senha, model.Senha) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "E-mail ou senha inválidos, ou conta desativada.");
            return View(model);
        }
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, usuario.TipoUsuario == "Admin" ? "Admin" : "Usuario")
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
        return usuario.TipoUsuario == "Admin" ? RedirectToAction("Index", "Admin") : RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AcessoNegado() => View();
}
