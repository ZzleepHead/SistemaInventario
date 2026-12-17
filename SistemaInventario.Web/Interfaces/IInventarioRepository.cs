using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IInventarioRepository
    {
        List<InventarioSaldo> Listar(
            string? codigo,
            string? descripcion,
            int? idUbicacion,
            int? idEstado);
    }
}