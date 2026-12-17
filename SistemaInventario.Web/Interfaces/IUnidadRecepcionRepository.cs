
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IUnidadRecepcionRepository
    {
        List<UnidadRecepcion> ListarPorArticulo(int idArticulo);
    }
}
