
using System.ComponentModel.DataAnnotations;

namespace SistemaInventario.Web.Models
{
    public class Recepcion
    {
        public int IdRecepcion { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una orden de compra.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una orden válida.")]
        public int IdOrdenCompra { get; set; }
        public string? NumeroRecepcion { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el proveedor.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proveedor válido.")]
        public int? IdProveedor { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el tipo de recepción.")]
        public string TipoRecepcion { get; set; } = "LOCAL";

        [StringLength(9, ErrorMessage = "El número de entrega debe tener 9 dígitos.")]
        [RegularExpression(@"^\d{9}$",
            ErrorMessage = "El número de entrega debe contener exactamente 9 dígitos.")]
        public string? NumeroEntrega { get; set; }

        [StringLength(11)]
        [RegularExpression(@"^\d{11}$",
            ErrorMessage = "El RUC debe contener exactamente 11 dígitos.")]
        public string? RUCProveedor { get; set; }

        public DateTime FechaRecepcion { get; set; } = DateTime.Now;

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una ubicación válida.")]
        public int IdUbicacionRecepcion { get; set; }

        public string Estado { get; set; } = "REGISTRADA";

        [StringLength(300, ErrorMessage = "La observación no puede superar los 300 caracteres.")]
        public string? Observacion { get; set; }

        public DateTime FechaRegistro { get; set; }

        // Datos adicionales para mostrar en pantalla
        public string? CodigoUbicacion { get; set; }

        public string? RazonSocialProveedor { get; set; }

        // Datos adicionales para el listado de recepciones
        public string? CodigoProveedor { get; set; }

        public string? OrdenesCompra { get; set; }

        public int TotalDetalles { get; set; }

        public int TotalUnidadesRecibidas { get; set; }
    }
}
