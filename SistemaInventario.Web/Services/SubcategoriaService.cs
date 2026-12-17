using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Services
{
    public class SubcategoriaService : ISubcategoriaService
    {
        private readonly ISubcategoriaRepository _subcategoriaRepository;

        public SubcategoriaService(
            ISubcategoriaRepository subcategoriaRepository)
        {
            _subcategoriaRepository = subcategoriaRepository;
        }

        public List<Subcategoria> ListarTodas()
        {
            return _subcategoriaRepository.ListarTodas();
        }

        public Subcategoria? ObtenerPorId(int id)
        {
            return _subcategoriaRepository.ObtenerPorId(id);
        }

        public bool Registrar(Subcategoria subcategoria)
        {
            return _subcategoriaRepository.Registrar(subcategoria);
        }

        public bool Actualizar(Subcategoria subcategoria)
        {
            return _subcategoriaRepository.Actualizar(subcategoria);
        }

        public bool CambiarEstado(int id, bool estado)
        {
            return _subcategoriaRepository.CambiarEstado(id, estado);
        }
    }
}