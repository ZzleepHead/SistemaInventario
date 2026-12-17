
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IRecepcionDetalleService
    {
        List<RecepcionDetalle> ListarPorRecepcion(int idRecepcion);
    }
}
