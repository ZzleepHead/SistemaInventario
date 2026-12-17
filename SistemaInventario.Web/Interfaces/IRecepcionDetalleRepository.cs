
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IRecepcionDetalleRepository
    {
        List<RecepcionDetalle> ListarPorRecepcion(int idRecepcion);
    }
}
