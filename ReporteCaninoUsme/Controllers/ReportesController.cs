using Microsoft.AspNetCore.Mvc; // Traigo lo necesario para construir el controlador MVC
using Microsoft.EntityFrameworkCore; // Traigo EF Core para poder hacer las consultas async a la base de datos
using ReporteCaninoUsme.Data; // Traigo el contexto de base de datos
using ReporteCaninoUsme.Models; // Traigo el modelo Reporte

namespace ReporteCaninoUsme.Controllers
{
    // Aquí controlo todo el flujo de crear y consultar reportes ciudadanos
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context; // Guardo la referencia al contexto de base de datos
        private readonly IWebHostEnvironment _entorno; // Uso esto para saber dónde queda físicamente wwwroot

        // Recibo el contexto y el entorno por inyección de dependencias
        public ReportesController(ApplicationDbContext context, IWebHostEnvironment entorno)
        {
            _context = context;
            _entorno = entorno;
        }

        // Muestro la lista de todos los reportes, del más reciente al más antiguo
        public async Task<IActionResult> Index()
        {
            var reportes = await _context.Reportes
                .OrderByDescending(r => r.FechaReporte)
                .ToListAsync();
            return View(reportes);
        }

        // Muestro el detalle de un solo reporte
        public async Task<IActionResult> Details(int id)
        {
            var reporte = await _context.Reportes.FirstOrDefaultAsync(r => r.Id == id);

            // Si no encuentro el reporte, devuelvo un 404
            if (reporte == null)
            {
                return NotFound();
            }

            return View(reporte);
        }

        // Muestro el formulario vacío para crear un nuevo reporte
        public IActionResult Create()
        {
            return View();
        }

        // Recibo el formulario diligenciado y guardo el nuevo reporte
        [HttpPost]
        [ValidateAntiForgeryToken] // Protejo el formulario contra ataques CSRF
        public async Task<IActionResult> Create(Reporte reporte, IFormFile? archivoImagen)
        {
            // Valido que los campos obligatorios del modelo estén correctos
            if (!ModelState.IsValid)
            {
                return View(reporte);
            }

            // Si el ciudadano subió una imagen, la guardo en wwwroot/uploads
            if (archivoImagen != null && archivoImagen.Length > 0)
            {
                // Valido que el archivo sea realmente una imagen por su extensión
                var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(archivoImagen.FileName).ToLowerInvariant();

                if (!extensionesPermitidas.Contains(extension))
                {
                    ModelState.AddModelError("ImagenRuta", "Solo se permiten imágenes en formato JPG, PNG o WEBP.");
                    return View(reporte);
                }

                // Genero un nombre único para no sobrescribir imágenes con el mismo nombre
                var nombreArchivo = $"{Guid.NewGuid()}{extension}";
                var carpetaUploads = Path.Combine(_entorno.WebRootPath, "uploads");

                // Creo la carpeta de uploads si todavía no existe
                if (!Directory.Exists(carpetaUploads))
                {
                    Directory.CreateDirectory(carpetaUploads);
                }

                var rutaCompleta = Path.Combine(carpetaUploads, nombreArchivo);

                // Copio el archivo físicamente al disco
                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await archivoImagen.CopyToAsync(stream);
                }

                // Guardo en el modelo solo la ruta relativa, no la ruta física completa
                reporte.ImagenRuta = $"/uploads/{nombreArchivo}";
            }

            // Registro la fecha de creación en el momento exacto del guardado
            reporte.FechaReporte = DateTime.Now;

            // Agrego el reporte al contexto y guardo los cambios en la base de datos
            _context.Reportes.Add(reporte);
            await _context.SaveChangesAsync();

            // Redirijo al listado para que el ciudadano vea su reporte ya publicado
            return RedirectToAction(nameof(Index));
        }
    }
}
