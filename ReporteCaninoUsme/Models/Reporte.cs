using System.ComponentModel.DataAnnotations; // Traigo las anotaciones para poder validar los campos del formulario

namespace ReporteCaninoUsme.Models
{
    // Aquí defino la clase que representa un reporte ciudadano de un perro en condición de calle
    public class Reporte
    {
        // Identificador único del reporte, se genera solo en la base de datos
        public int Id { get; set; }

        // Guardo el barrio donde fue visto el animal, es obligatorio
        [Required(ErrorMessage = "El barrio es obligatorio.")]
        [StringLength(100, ErrorMessage = "El barrio no puede superar los 100 caracteres.")]
        [Display(Name = "Barrio")]
        public string Barrio { get; set; } = string.Empty;

        // Guardo la dirección exacta o punto de referencia del avistamiento
        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(200, ErrorMessage = "La dirección no puede superar los 200 caracteres.")]
        [Display(Name = "Dirección")]
        public string Direccion { get; set; } = string.Empty;

        // Guardo la descripción del animal y cualquier observación adicional del ciudadano
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        [Display(Name = "Descripción del caso")]
        public string Descripcion { get; set; } = string.Empty;

        // Guardo solo la ruta relativa de la imagen, el archivo físico queda en wwwroot/uploads
        [Display(Name = "Imagen")]
        public string? ImagenRuta { get; set; }

        // Registro automáticamente la fecha y hora en la que se crea el reporte
        [Display(Name = "Fecha del reporte")]
        public DateTime FechaReporte { get; set; } = DateTime.Now;
    }
}
