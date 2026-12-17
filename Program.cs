using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using petmatch_mvc.Data;
using petmatch_mvc.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<PetMatchContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PetMatch")));
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Conta/Login";
        options.AccessDeniedPath = "/Conta/AcessoNegado";
        options.Cookie.Name = "PetMatch.Auth";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Cria/atualiza o administrador inicial somente quando as credenciais forem configuradas.
using (var scope = app.Services.CreateScope())
{
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    var db = scope.ServiceProvider.GetRequiredService<PetMatchContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();
    var emailAdmin = config["Admin:Email"];
    var senhaAdmin = config["Admin:SenhaInicial"];
    if (!string.IsNullOrWhiteSpace(emailAdmin) && !string.IsNullOrWhiteSpace(senhaAdmin))
    {
        var admin = db.Usuario.FirstOrDefault(u => u.Email == emailAdmin);
        if (admin == null)
        {
            admin = new Usuario { Nome = "Administrador", Email = emailAdmin, TipoUsuario = "Admin", Status = true };
            admin.Senha = hasher.HashPassword(admin, senhaAdmin);
            db.Usuario.Add(admin);
            db.SaveChanges();
        }
        else if (admin.TipoUsuario != "Admin")
        {
            admin.TipoUsuario = "Admin";
            admin.Status = true;
            db.SaveChanges();
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
