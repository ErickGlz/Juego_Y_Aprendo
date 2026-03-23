using Juego_Y_Aprendo.Models.Entities;
using Juego_Y_Aprendo.Repositories;
using Juego_Y_Aprendo.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<SistemaJuegosContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("MyConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("MyConnection"))
    ));

builder.Services.AddTransient(typeof(Repository<>), typeof(Repository<>));
builder.Services.AddScoped<UsuarioService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();