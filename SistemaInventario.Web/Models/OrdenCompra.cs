
using System.ComponentModel.DataAnnotations;

namespace SistemaInventario.Web.Models
{
    public class OrdenCompra
    {
        public int IdOrdenCompra { get; set; }

        public string? NumeroOrden { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un proveedor.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proveedor válido.")]
        public int IdProveedor { get; set; }

        [Required(ErrorMessage = "La fecha de orden es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaOrden { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        public DateTime? FechaEntregaEstimada { get; set; }

        public string Estado { get; set; } = "PENDIENTE";

        [StringLength(300, ErrorMessage = "La observación no puede superar los 300 caracteres.")]
        public string? Observacion { get; set; }

        public DateTime FechaRegistro { get; set; }

        // Datos adicionales para mostrar en las vistas
        public string? CodigoProveedor { get; set; }
        public string? RazonSocialProveedor { get; set; }


    }
}
