
using System.ComponentModel.DataAnnotations;

namespace SistemaInventario.Web.Models
{
    public class Subcategoria
    {
        public int IdSubcategoria { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una categoría.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría válida.")]
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(200, ErrorMessage = "El nombre no puede superar los 200 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string? Descripcion { get; set; }

        public bool Estado { get; set; } = true;

        // Datos adicionales para mostrar en las vistas
        public string NombreCategoria { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }

        public int TotalArticulos { get; set; }
    }
}
