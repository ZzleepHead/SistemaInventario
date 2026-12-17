using System.ComponentModel.DataAnnotations;

namespace SistemaInventario.Web.Models
{
    public class OrdenCompraFiltro
    {
        public string? NumeroOrden { get; set; }

        public int? IdProveedor { get; set; }

        public string? Estado { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaDesde { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaHasta { get; set; }

        public int Pagina { get; set; } = 1;

        public int RegistrosPorPagina { get; set; } = 10;
    }
}