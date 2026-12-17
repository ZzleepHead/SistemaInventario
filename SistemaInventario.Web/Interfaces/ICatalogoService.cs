
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface ICatalogoService
    {
        List<Categoria> ListarCategorias();

        List<Subcategoria> ListarSubcategorias(int idCategoria);

        List<UnidadMedida> ListarUnidadesMedida();
    }
}
