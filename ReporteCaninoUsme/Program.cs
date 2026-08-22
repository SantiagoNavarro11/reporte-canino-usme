using Microsoft.EntityFrameworkCore; // Traigo EF Core para poder registrar el contexto de base de datos
using ReporteCaninoUsme.Data; // Traigo mi contexto de base de datos

var builder = WebApplication.CreateBuilder(args); // Empiezo a construir la aplicación

// Registro los servicios de MVC (controladores + vistas Razor)
builder.Services.AddControllersWithViews();

// Registro mi contexto de base de datos y le indico que use SQL Server con la cadena de conexión del appsettings
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build(); // Ya con todo configurado, construyo la aplicación

// Configuro el manejo de errores según el entorno
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection(); // Redirijo automáticamente a HTTPS
app.UseStaticFiles(); // Habilito el uso de archivos estáticos (CSS, JS, imágenes en wwwroot)

app.UseRouting(); // Habilito el sistema de rutas de MVC

app.UseAuthorization(); // Dejo esto preparado aunque esta versión no maneja usuarios ni roles

// Defino la ruta por defecto: si no se especifica nada, entro directo al listado de reportes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Reportes}/{action=Index}/{id?}");

app.Run(); // Inicio la aplicación
