
namespace SistemaInventario.Web.Models
{
    public class RecepcionDetalle
    {
        public int IdDetalleRecepcion { get; set; }
        public int IdRecepcion { get; set; }
        public int IdDetalleOrden { get; set; }

        public string? NumeroOrden { get; set; }

        public int IdArticulo { get; set; }
        public string? CodigoArticulo { get; set; }
        public string? DescripcionArticulo { get; set; }

        public int IdUM { get; set; }
        public string? NombreUM { get; set; }
        public string? AbreviaturaUM { get; set; }

        public int CantidadRecibida { get; set; }
        public int FactorConversionAplicado { get; set; }
        public long CantidadEquivalenteBase { get; set; }

        public string? UnidadBase { get; set; }

        public int IdEstado { get; set; }
        public string? CodigoEstado { get; set; }
        public string? NombreEstado { get; set; }

        public int IdUbicacion { get; set; }
        public string? CodigoUbicacion { get; set; }

        public string? Observacion { get; set; }
    }
}
