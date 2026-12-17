
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Services
{
    public class OrdenCompraService : IOrdenCompraService
    {
        private readonly IOrdenCompraRepository _ordenCompraRepository;

        public OrdenCompraService(
            IOrdenCompraRepository ordenCompraRepository)
        {
            _ordenCompraRepository = ordenCompraRepository;
        }

        public int Registrar(OrdenCompra ordenCompra)
        {
            return _ordenCompraRepository.Registrar(ordenCompra);
        }

        public OrdenCompraPaginado ListarFiltrado(OrdenCompraFiltro filtro)
        {
            return _ordenCompraRepository.ListarFiltrado(filtro);
        }

        public List<OrdenCompra> ListarDisponiblesParaRecepcion()
        {
            return _ordenCompraRepository.ListarDisponiblesParaRecepcion();
        }
    }
}
