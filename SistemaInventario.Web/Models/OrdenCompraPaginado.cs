namespace SistemaInventario.Web.Models
{
    public class OrdenCompraPaginado
    {
        public List<OrdenCompra> Ordenes { get; set; } = new();

        public int TotalRegistros { get; set; }

        public int PaginaActual { get; set; }

        public int RegistrosPorPagina { get; set; }

        public int TotalPaginas =>
            (int)Math.Ceiling(
                (double)TotalRegistros / RegistrosPorPagina
            );
    }
}