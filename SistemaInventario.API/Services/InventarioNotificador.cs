using Microsoft.AspNetCore.SignalR;
using SistemaInventario.API.Hubs;
using SistemaInventario.API.Interfaces;

namespace SistemaInventario.API.Services;

public sealed class InventarioNotificador : IInventarioNotificador
{
    private readonly IHubContext<InventarioHub> _hubContext;
    public InventarioNotificador(IHubContext<InventarioHub> hubContext) => _hubContext = hubContext;

    public Task NotificarActualizacionAsync(object datos, CancellationToken cancellationToken = default) =>
        _hubContext.Clients.Group(InventarioHub.GrupoInventario)
            .SendAsync("InventarioActualizado", datos, cancellationToken);
}
