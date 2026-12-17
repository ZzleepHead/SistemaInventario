using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Services
{
    public class UnidadMedidaService : IUnidadMedidaService
    {
        private readonly IUnidadMedidaRepository _repository;

        public UnidadMedidaService(IUnidadMedidaRepository repository)
        {
            _repository = repository;
        }

        public List<UnidadMedida> ListarTodas()
        {
            return _repository.ListarTodas();
        }

        public UnidadMedida? ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public bool Registrar(UnidadMedida unidad)
        {
            return _repository.Registrar(unidad);
        }

        public bool Actualizar(UnidadMedida unidad)
        {
            return _repository.Actualizar(unidad);
        }

        public bool CambiarEstado(int id, bool estado)
        {
            return _repository.CambiarEstado(id, estado);
        }
    }
}