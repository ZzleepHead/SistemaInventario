using System.Net.Http.Json;
using SistemaInventario.Web.Interfaces;

namespace SistemaInventario.Web.Services;

public sealed class InventarioNotificationPublisher : IInventarioNotificationPublisher
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<InventarioNotificationPublisher> _logger;

    public InventarioNotificationPublisher(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<InventarioNotificationPublisher> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task PublicarActualizacionAsync(
        string mensaje,
        int? idRecepcion = null,
        CancellationToken cancellationToken = default)
    {
        var apiKey = _configuration["SignalR:NotificationApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            _logger.LogWarning(
                "No se publicó el evento SignalR: falta configurar SignalR:NotificationApiKey en MVC.");
            return;
        }

        using var request = new HttpRequestMessage(
            HttpMethod.Post, "api/internal/inventory-notifications")
        {
            Content = JsonContent.Create(new { mensaje, idRecepcion })
        };
        request.Headers.TryAddWithoutValidation("X-Notification-Key", apiKey);

        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "La API rechazó la notificación SignalR. Código HTTP: {StatusCode}.",
                    (int)response.StatusCode);
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex,
                "No fue posible enviar la notificación de inventario a la API.");
        }
        catch (OperationCanceledException ex)
        {
            // La recepción ya fue confirmada en SQL; la notificación nunca debe
            // convertir una operación exitosa en un error visible para el usuario.
            _logger.LogWarning(ex,
                "La notificación de inventario fue cancelada o excedió el tiempo de espera.");
        }
    }
}
