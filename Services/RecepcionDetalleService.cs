
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Services
{
    public class RecepcionDetalleService : IRecepcionDetalleService
    {
        private readonly IRecepcionDetalleRepository _repository;

        public RecepcionDetalleService(
            IRecepcionDetalleRepository repository)
        {
            _repository = repository;
        }

        public List<RecepcionDetalle> ListarPorRecepcion(int idRecepcion)
        {
            if (idRecepcion <= 0)
            {
                throw new ArgumentException(
                    "El identificador de la recepción no es válido.");
            }

            return _repository.ListarPorRecepcion(idRecepcion);
        }
    }
}
