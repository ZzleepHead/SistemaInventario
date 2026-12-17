
using System.ComponentModel.DataAnnotations;

namespace SistemaInventario.Web.Models
{
    public class DetalleRecepcion
    {
        public int IdDetalleRecepcion { get; set; }

        public int IdRecepcion { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un detalle de orden.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un detalle válido.")]
        public int IdDetalleOrden { get; set; }

        public int IdArticulo { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una unidad de medida.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una unidad válida.")]
        public int IdUM { get; set; }

        [Required(ErrorMessage = "La cantidad recibida es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public int CantidadRecibida { get; set; }

        public int IdEstado { get; set; }

        public int IdUbicacion { get; set; }

        public int FactorConversionAplicado { get; set; }

        [StringLength(200, ErrorMessage = "La observación no puede superar los 200 caracteres.")]
        public string? Observacion { get; set; }

        // Datos adicionales para mostrar en pantalla
        public string? CodigoArticulo { get; set; }

        public string? DescripcionArticulo { get; set; }

        public string? NombreUM { get; set; }

        public string? AbreviaturaUM { get; set; }

        public string? EstadoInventario { get; set; }

        public string? CodigoUbicacion { get; set; }

        public decimal CantidadEquivalenteBase =>
            CantidadRecibida * FactorConversionAplicado;
    }
}
