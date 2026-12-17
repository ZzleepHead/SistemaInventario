using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.ApiClients;

public interface IInventarioApiClient
{
    Task<IReadOnlyList<InventarioSaldo>> ListarAsync(
        string? codigo, string? descripcion, int? idUbicacion, int? idEstado,
        CancellationToken cancellationToken = default);
}
