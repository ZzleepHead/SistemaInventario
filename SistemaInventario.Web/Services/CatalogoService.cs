
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Services
{
    public class CatalogoService : ICatalogoService
    {
        private readonly ICatalogoRepository _catalogoRepository;

        public CatalogoService(ICatalogoRepository catalogoRepository)
        {
            _catalogoRepository = catalogoRepository;
        }

        public List<Categoria> ListarCategorias()
        {
            return _catalogoRepository.ListarCategorias();
        }

        public List<Subcategoria> ListarSubcategorias(int idCategoria)
        {
            return _catalogoRepository.ListarSubcategorias(idCategoria);
        }

        public List<UnidadMedida> ListarUnidadesMedida()
        {
            return _catalogoRepository.ListarUnidadesMedida();
        }
    }
}
