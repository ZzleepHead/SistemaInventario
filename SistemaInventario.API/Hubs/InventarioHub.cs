using Microsoft.AspNetCore.SignalR;

namespace SistemaInventario.API.Hubs;

public sealed class InventarioHub : Hub
{
    public const string GrupoInventario = "inventario";

    public override async Task OnConnectedAsync()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, GrupoInventario);
        await base.OnConnectedAsync();
    }
}
