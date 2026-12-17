using SistemaInventario.API.Models;

namespace SistemaInventario.API.Interfaces;

public interface IInventarioService
{
    List<InventarioSaldo> Listar(string? codigo, string? descripcion, int? idUbicacion, int? idEstado);
}
