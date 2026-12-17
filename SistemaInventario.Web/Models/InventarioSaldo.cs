
namespace SistemaInventario.Web.Models
{
    public class InventarioSaldo
    {
        public int IdArticulo { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        public string Categoria { get; set; } = string.Empty;
        public string? Subcategoria { get; set; }

        public string CodigoEstado { get; set; } = string.Empty;
        public string EstadoInventario { get; set; } = string.Empty;

        public string Ubicacion { get; set; } = string.Empty;

        public int Cantidad { get; set; }
        public string UnidadMedida { get; set; } = string.Empty;

        public int StockMinimo { get; set; }
        public long StockEquivalente { get; set; }

        public string SituacionStock { get; set; } = string.Empty;
    }
}
