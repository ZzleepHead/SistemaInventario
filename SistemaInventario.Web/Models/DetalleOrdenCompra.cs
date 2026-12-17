using System.ComponentModel.DataAnnotations;

namespace SistemaInventario.Web.Models
{
    public class DetalleOrdenCompra
    {
        public int IdDetalleOrden { get; set; }
        public int IdOrdenCompra { get; set; }
        [Required(ErrorMessage = "Debe seleccionar un artículo.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un artículo válido.")]
        public int IdArticulo { get; set; }
        [Required(ErrorMessage = "Debe seleccionar una unidad de medida.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una unidad válida.")]
        public int IdUM { get; set; }
        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public int CantidadSolicitada { get; set; }
        [Range(typeof(decimal), "0", "999999999", ErrorMessage = "El precio unitario no puede ser negativo.")]
        public decimal? PrecioUnitario { get; set; }
        [StringLength(100, ErrorMessage = "La observación no puede superar los 100 caracteres.")]
        public string? Observacion { get; set; }
        public string? CodigoArticulo { get; set; }
        public string? DescripcionArticulo { get; set; }
        public string? NombreUM { get; set; }
        public string? AbreviaturaUMBase { get; set; }
        public long CantidadRecibidaBase { get; set; }
        public long CantidadPendienteBase { get; set; }
        public decimal Subtotal => CantidadSolicitada * (PrecioUnitario ?? 0);
        public int FactorConversionSolicitada { get; set; }
    }
}