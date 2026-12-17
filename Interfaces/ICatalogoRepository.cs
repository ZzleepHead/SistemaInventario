using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface ICatalogoRepository
    {
        List<Categoria> ListarCategorias();

        List<Subcategoria> ListarSubcategorias(int idCategoria);

        List<UnidadMedida> ListarUnidadesMedida();
    }
}
