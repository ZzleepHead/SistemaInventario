using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Services
{
    public class ProveedorService : IProveedorService
    {
        private readonly IProveedorRepository _repository;

        public ProveedorService(IProveedorRepository repository)
        {
            _repository = repository;
        }

        public List<Proveedor> ListarTodos()
        {
            return _repository.ListarTodos();
        }

        public Proveedor? ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public bool Registrar(Proveedor proveedor)
        {
            return _repository.Registrar(proveedor);
        }

        public bool Actualizar(Proveedor proveedor)
        {
            return _repository.Actualizar(proveedor);
        }

        public bool CambiarEstado(int id, bool estado)
        {
            return _repository.CambiarEstado(id, estado);
        }
    }
}