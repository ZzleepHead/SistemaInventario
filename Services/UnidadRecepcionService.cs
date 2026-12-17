
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Services
{
    public class UnidadRecepcionService : IUnidadRecepcionService
    {
        private readonly IUnidadRecepcionRepository _repository;

        public UnidadRecepcionService(
            IUnidadRecepcionRepository repository)
        {
            _repository = repository;
        }

        public List<UnidadRecepcion> ListarPorArticulo(int idArticulo)
        {
            if (idArticulo <= 0)
                throw new ArgumentException("El artículo no es válido.");

            return _repository.ListarPorArticulo(idArticulo);
        }
    }
}
