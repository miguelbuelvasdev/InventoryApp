using Backend.Data;
using Backend.Middleware;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;
using DotNetEnv;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// 📦 Configuración de servicios
builder.Services.AddControllers(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
    options.Filters.Add<ValidateModelFilter>();
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

// ⚙️ Configurar Entity Framework Core para usar PostgreSQL (conectado a Supabase)
builder.Services.AddDbContext<AppDbContext>(options =>
{
    // Lee la cadena de conexión desde appsettings.json y reemplaza la variable de entorno.
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    var password = Environment.GetEnvironmentVariable("SUPABASE_PASSWORD");
    if (!string.IsNullOrEmpty(password))
    {
        connectionString = connectionString.Replace("${SUPABASE_PASSWORD}", password);
    }
    options.UseNpgsql(connectionString);

    // Si la aplicación está en modo de desarrollo, habilita el registro de datos sensibles.
    // Esto es útil para depurar, ya que muestra los valores de los parámetros en las consultas SQL.
    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
    }
});

// 🌐 Configurar CORS (permite solicitudes desde el frontend Vue)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp",
        policy => policy // Define una política llamada "AllowVueApp"
            .WithOrigins("http://localhost:5173") // URL del frontend Vue local
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// 📘 Configurar Swagger/OpenAPI (documentación de la API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Inventory App API",
        Description = "API para la gestión de inventario, ventas, compras y reportes.",
        Contact = new OpenApiContact
        {
            Name = "Miguel Buelvas",
            Email = "miguelbuelvasdev@gmail.com"
        }
    });

    // Habilita el uso de anotaciones (como [SwaggerOperation]) en los controladores.
    options.EnableAnnotations();
});

var app = builder.Build();

// 🚀 Configurar el pipeline de la aplicación
// El orden en que se configuran los middleware es importante.
if (app.Environment.IsDevelopment())
{
    // En desarrollo, habilita la UI de Swagger para probar la API fácilmente.
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirige las solicitudes HTTP a HTTPS para mayor seguridad.
app.UseHttpsRedirection();

app.UseCors("AllowVueApp");

app.UseAuthorization();

app.MapControllers();

app.Run();
