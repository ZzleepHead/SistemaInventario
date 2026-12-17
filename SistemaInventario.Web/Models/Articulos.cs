using System.ComponentModel.DataAnnotations;

namespace SistemaInventario.Web.Models
{
    public class Articulo
    {
        public int IdArticulo { get; set; }

        [Required(ErrorMessage = "Ingrese el código del artículo.")]
        [StringLength(60, ErrorMessage = "El código no puede superar los 60 caracteres.")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la descripción del artículo.")]
        [StringLength(400, ErrorMessage = "La descripción no puede superar los 400 caracteres.")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione una categoría.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría válida.")]
        public int IdCategoria { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una subcategoría válida.")]
        public int? IdSubcategoria { get; set; }

        [Required(ErrorMessage = "Seleccione una unidad de medida.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una unidad válida.")]
        public int IdUMBase { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock mínimo no puede ser negativo.")]
        public int StockMinimo { get; set; }

        [Required(ErrorMessage = "Seleccione el tipo de producto.")]
        [RegularExpression("FOOD|NON FOOD",
            ErrorMessage = "Seleccione FOOD o NON FOOD.")]
        public string TipoProducto { get; set; } = string.Empty;

        public bool Estado { get; set; } = true;

        public DateTime FechaRegistro { get; set; }

        public string NombreCategoria { get; set; } = string.Empty;

        public string NombreSubcategoria { get; set; } = string.Empty;

        public string NombreUM { get; set; } = string.Empty;
    }
}
