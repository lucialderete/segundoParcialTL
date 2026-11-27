using System.Globalization;
using Microsoft.Data.Sqlite;
using Serilog;

var cultura = (CultureInfo)CultureInfo.GetCultureInfo("es-AR").Clone();
cultura.NumberFormat.NumberDecimalSeparator = ".";
cultura.NumberFormat.NumberGroupSeparator = "";
CultureInfo.DefaultThreadCurrentCulture = cultura;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(config => config.ReadFrom.Configuration(builder.Configuration));

string origenDeDatos = builder.Configuration["OrigenDeDatos"] ?? "Sqlite";

if (origenDeDatos == "Falso")
{
    builder.Services.AddSingleton<BaseFalsa>();
    builder.Services.AddScoped<IAeropuertoRepository, AeropuertoRepositoryFalso>();
    builder.Services.AddScoped<IVueloRepository, VueloRepositoryFalso>();
    builder.Services.AddScoped<IPasajeroRepository, PasajeroRepositoryFalso>();
    builder.Services.AddScoped<IReservaRepository, ReservaRepositoryFalso>();
    builder.Services.AddScoped<IUsuarioRepository, UsuarioRepositoryFalso>();
    builder.Services.AddScoped<IEquipajeRepository, EquipajeRepositoryFalso>();
}
else
{
    string cadenaConexion = builder.Configuration.GetConnectionString("AeroTaller")
        ?? throw new InvalidOperationException("Falta la cadena de conexión 'AeroTaller' en appsettings.json");
    CrearBaseSiNoExiste(cadenaConexion);

    builder.Services.AddSingleton(new ConexionDb(cadenaConexion));
    builder.Services.AddScoped<IAeropuertoRepository, AeropuertoRepository>();
    builder.Services.AddScoped<IVueloRepository, VueloRepository>();
    builder.Services.AddScoped<IPasajeroRepository, PasajeroRepository>();
    builder.Services.AddScoped<IReservaRepository, ReservaRepository>();
    builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
    builder.Services.AddScoped<IEquipajeRepository, EquipajeRepository>();
}

builder.Services.AddScoped<IReservaService, ReservaService>();
builder.Services.AddScoped<IPasajeroService, PasajeroService>();
builder.Services.AddScoped<IVueloService, VueloService>();
builder.Services.AddScoped<IEquipajeService, EquipajeService>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAutenticacionService, AutenticacionService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseExceptionHandler("/Home/Error");
app.UseStaticFiles();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Logger.LogInformation("AeroTaller arrancó con datos de origen {OrigenDeDatos}", origenDeDatos);

app.Run();

static void CrearBaseSiNoExiste(string cadenaConexion)
{
    var archivo = new SqliteConnectionStringBuilder(cadenaConexion).DataSource;
    if (File.Exists(archivo)) return;

    using var conexion = new SqliteConnection(cadenaConexion);
    conexion.Open();

    using var comando = conexion.CreateCommand();
    comando.CommandText = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "aerotaller.sql"));
    comando.ExecuteNonQuery();
}