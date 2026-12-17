
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IUnidadRecepcionService
    {
        List<UnidadRecepcion> ListarPorArticulo(int idArticulo);
    }
}
