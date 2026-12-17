namespace SistemaInventario.Web.Interfaces;

public interface IInventarioNotificationPublisher
{
    Task PublicarActualizacionAsync(
        string mensaje,
        int? idRecepcion = null,
        CancellationToken cancellationToken = default);
}
