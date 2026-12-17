
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IDetalleOrdenCompraService
    {
        List<DetalleOrdenCompra> ListarPorOrden(int idOrdenCompra);
        void Agregar(DetalleOrdenCompra detalle);
    }


}
