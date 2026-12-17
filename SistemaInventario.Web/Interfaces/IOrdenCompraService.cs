using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IOrdenCompraService
    {
        int Registrar(OrdenCompra ordenCompra);

        OrdenCompraPaginado ListarFiltrado(OrdenCompraFiltro filtro);

        List<OrdenCompra> ListarDisponiblesParaRecepcion();
    }
}