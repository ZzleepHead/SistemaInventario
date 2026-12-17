namespace SistemaInventario.API.Interfaces;

public interface IInventarioNotificador
{
    Task NotificarActualizacionAsync(object datos, CancellationToken cancellationToken = default);
}
