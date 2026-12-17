using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using SistemaInventario.API.Interfaces;

namespace SistemaInventario.API.Controllers;

[ApiController]
[Route("api/internal/inventory-notifications")]
public sealed class NotificacionesInventarioController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly IInventarioNotificador _notificador;

    public NotificacionesInventarioController(
        IConfiguration configuration,
        IInventarioNotificador notificador)
    {
        _configuration = configuration;
        _notificador = notificador;
    }

    [HttpPost]
    public async Task<IActionResult> Publicar(
        [FromBody] NotificacionInventarioRequest request,
        CancellationToken cancellationToken)
    {
        var configuredKey = _configuration["SignalR:NotificationApiKey"];
        if (string.IsNullOrWhiteSpace(configuredKey))
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { message = "La notificación interna no está configurada." });

        if (!Request.Headers.TryGetValue("X-Notification-Key", out var suppliedKey))
            return Unauthorized();

        var expected = Encoding.UTF8.GetBytes(configuredKey);
        var supplied = Encoding.UTF8.GetBytes(suppliedKey.ToString());
        if (expected.Length != supplied.Length ||
            !CryptographicOperations.FixedTimeEquals(expected, supplied))
            return Unauthorized();

        await _notificador.NotificarActualizacionAsync(new
        {
            mensaje = request.Mensaje,
            idRecepcion = request.IdRecepcion,
            fecha = DateTimeOffset.UtcNow
        }, cancellationToken);

        return Accepted();
    }
}

public sealed record NotificacionInventarioRequest(string Mensaje, int? IdRecepcion);
