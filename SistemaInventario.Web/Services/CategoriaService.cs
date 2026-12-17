using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public List<Categoria> Listar()
        {
            return _categoriaRepository.Listar();
        }

        public bool Registrar(Categoria categoria)
        {
            return _categoriaRepository.Registrar(categoria);
        }

        public bool Actualizar(Categoria categoria)
        {
            return _categoriaRepository.Actualizar(categoria);
        }

        public bool CambiarEstado(int idCategoria, bool estado)
        {
            return _categoriaRepository.CambiarEstado(idCategoria, estado);
        }
    }
}
