using System.Net.Http.Json;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.ApiClients;

public sealed class InventarioApiClient : IInventarioApiClient
{
    private readonly HttpClient _httpClient;

    public InventarioApiClient(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<IReadOnlyList<InventarioSaldo>> ListarAsync(
        string? codigo, string? descripcion, int? idUbicacion, int? idEstado,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>();

        if (!string.IsNullOrWhiteSpace(codigo))
            query.Add($"codigo={Uri.EscapeDataString(codigo)}");
        if (!string.IsNullOrWhiteSpace(descripcion))
            query.Add($"descripcion={Uri.EscapeDataString(descripcion)}");
        if (idUbicacion.HasValue)
            query.Add($"idUbicacion={idUbicacion.Value}");
        if (idEstado.HasValue)
            query.Add($"idEstado={idEstado.Value}");

        var url = "api/inventario";
        if (query.Count > 0)
            url += "?" + string.Join("&", query);

        using var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<InventarioSaldo>>(
            cancellationToken: cancellationToken) ?? [];
    }
}
