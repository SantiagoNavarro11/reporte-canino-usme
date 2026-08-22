using Microsoft.EntityFrameworkCore; // Traigo Entity Framework Core para manejar la conexión con la base de datos
using ReporteCaninoUsme.Models; // Traigo el modelo Reporte para poder mapearlo a una tabla

namespace ReporteCaninoUsme.Data
{
    // Aquí defino el contexto de base de datos que usa toda la aplicación
    public class ApplicationDbContext : DbContext
    {
        // Recibo las opciones de configuración (cadena de conexión) desde Program.cs
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Expongo la tabla Reportes para poder consultarla y modificarla desde el controlador
        public DbSet<Reporte> Reportes { get; set; }
    }
}
