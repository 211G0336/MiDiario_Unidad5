using Microsoft.AspNetCore.Authentication.Cookies;
using MiDiario_Unidad5.Models.Entities;
using MiDiario_Unidad5.Repositories;
using MiDiario_Unidad5.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMvc();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });


builder.Services.AddAuthorization();


builder.Services.AddDbContext<DiariodbContext>();
builder.Services.AddScoped(typeof(Repository<>));
builder.Services.AddScoped<UsuariosService>();
builder.Services.AddScoped<NotasService>();

//builder.Services.AddScoped<TransaccionesService>();
//builder.Services.AddScoped<CategoriasService>();

var app = builder.Build();


app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();