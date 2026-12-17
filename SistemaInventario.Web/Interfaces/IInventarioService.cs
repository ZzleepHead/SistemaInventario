using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IInventarioService
    {
        List<InventarioSaldo> Listar(
            string? codigo,
            string? descripcion,
            int? idUbicacion,
            int? idEstado);
    }
}