
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface ISubcategoriaRepository
    {
        List<Subcategoria> ListarTodas();

        Subcategoria? ObtenerPorId(int id);

        bool Registrar(Subcategoria subcategoria);

        bool Actualizar(Subcategoria subcategoria);

        bool CambiarEstado(int id, bool estado);
    }
}
