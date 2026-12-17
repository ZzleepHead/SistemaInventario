
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Services
{
    public class DetalleOrdenCompraService : IDetalleOrdenCompraService
    {
        private readonly IDetalleOrdenCompraRepository _detalleRepository;

        public DetalleOrdenCompraService(
            IDetalleOrdenCompraRepository detalleRepository)
        {
            _detalleRepository = detalleRepository;
        }

        public List<DetalleOrdenCompra> ListarPorOrden(int idOrdenCompra)
        {
            if (idOrdenCompra <= 0)
                throw new ArgumentException("El ID de la orden no es válido.");

            return _detalleRepository.ListarPorOrden(idOrdenCompra);
        }

        public void Agregar(DetalleOrdenCompra detalle)
        {
            if (detalle == null)
                throw new ArgumentNullException(nameof(detalle));

            if (detalle.IdOrdenCompra <= 0)
                throw new ArgumentException("La orden de compra no es válida.");

            if (detalle.IdArticulo <= 0)
                throw new ArgumentException("Debe seleccionar un artículo.");

            if (detalle.IdUM <= 0)
                throw new ArgumentException("Debe seleccionar una unidad de medida.");

            if (detalle.CantidadSolicitada <= 0)
                throw new ArgumentException("La cantidad debe ser mayor que cero.");

            if (detalle.PrecioUnitario < 0)
                throw new ArgumentException("El precio no puede ser negativo.");

            _detalleRepository.Agregar(detalle);
        }
    }
}
