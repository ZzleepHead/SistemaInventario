
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IRecepcionListadoService
    {
        List<Recepcion> Listar(
            string? numeroRecepcion,
            string? numeroOrden,
            int? idProveedor,
            string? tipoRecepcion,
            string? estado,
            DateTime? fechaDesde,
            DateTime? fechaHasta
        );
    }
}
