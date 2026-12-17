using SistemaInventario.API.Models;

namespace SistemaInventario.API.Interfaces;

public interface IInventarioRepository
{
    List<InventarioSaldo> Listar(string? codigo, string? descripcion, int? idUbicacion, int? idEstado);
}
