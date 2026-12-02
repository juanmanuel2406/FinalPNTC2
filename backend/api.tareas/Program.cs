using api.services.Data;
using api.services.Repositories;
using api.services.v1;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Servicios de la API.
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Permitir las conexiones desde Angular.
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:4200",
                "http://127.0.0.1:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Configurar la ubicación de la base SQLite.
var cadenaConexion = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=database/tareas.db");

if (!Path.IsPathRooted(cadenaConexion.DataSource))
{
    cadenaConexion.DataSource = Path.Combine(
        builder.Environment.ContentRootPath,
        cadenaConexion.DataSource);
}

var carpetaBase = Path.GetDirectoryName(cadenaConexion.DataSource);

if (!string.IsNullOrEmpty(carpetaBase))
{
    Directory.CreateDirectory(carpetaBase);
}

cadenaConexion.ForeignKeys = true;

// Evitar que queden conexiones reutilizables abiertas.
cadenaConexion.Pooling = false;

var cadenaConexionFinal = cadenaConexion.ToString();

// Registrar Entity Framework y los servicios.
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(cadenaConexionFinal);
});

builder.Services.AddScoped<IUsuarioRepository, UsuarioService>();
builder.Services.AddScoped<ITareaRepository, TareaService>();
builder.Services.AddScoped<IDashboardRepository, DashboardService>();

var app = builder.Build();

// Crear o actualizar las tablas mediante las migraciones.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.Migrate();
}

// Configurar SQLite sin los archivos auxiliares WAL y SHM.
// Se utiliza una conexión propia, después de cerrar el contexto anterior.
using (var conexion = new SqliteConnection(cadenaConexionFinal))
{
    conexion.Open();

    using var comando = conexion.CreateCommand();
    comando.CommandText = "PRAGMA journal_mode=DELETE;";

    var modo = comando.ExecuteScalar()?.ToString();

    if (!string.Equals(
        modo,
        "delete",
        StringComparison.OrdinalIgnoreCase))
    {
        throw new InvalidOperationException(
            "No se pudo configurar SQLite en modo DELETE. " +
            "Cerrá otras aplicaciones que estén utilizando la base de datos.");
    }
}

// Configurar las solicitudes HTTP.
app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.MapControllers();

app.Run();

public partial class Program { }