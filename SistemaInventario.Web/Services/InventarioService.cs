
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Services
{
    public class InventarioService : IInventarioService
    {
        private readonly IInventarioRepository _repository;

        public InventarioService(IInventarioRepository repository)
        {
            _repository = repository;
        }

        public List<InventarioSaldo> Listar(
            string? codigo,
            string? descripcion,
            int? idUbicacion,
            int? idEstado)
        {
            return _repository.Listar(
                codigo,
                descripcion,
                idUbicacion,
                idEstado);
        }
    }
}
