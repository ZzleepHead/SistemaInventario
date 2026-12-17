using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace SistemaInventario.Web.Hubs
{
    [Authorize]
    public sealed class InventarioHub : Hub
    {
    }
}
