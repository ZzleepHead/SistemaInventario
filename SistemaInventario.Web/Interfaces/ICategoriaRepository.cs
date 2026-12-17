
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface ICategoriaRepository
    {
        List<Categoria> Listar();

        bool Registrar(Categoria categoria);

        bool Actualizar(Categoria categoria);

        bool CambiarEstado(int idCategoria, bool estado);
    }
}
