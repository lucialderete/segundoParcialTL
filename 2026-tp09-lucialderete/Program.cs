using SistemaPresupuestos.Datos;
using SistemaPresupuestos.Interfaces;
using SistemaPresupuestos.Repositories;
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// 1. Obtener cadena de conexión de appsettings.json e inyectarla como Singleton (TP8 + TP9)
var cadena = builder.Configuration.GetConnectionString("SqliteConnectionString")!;
builder.Services.AddSingleton(new ConexionDb(cadena));

// 2. Registrar los repositorios con ciclo de vida Scoped (TP8)
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IPresupuestoRepository, PresupuestoRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

// 3. Habilitar sesión HTTP para el control de acceso (TP9 Punto 1)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseSession(); // Siempre antes de MapControllerRoute
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();