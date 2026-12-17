using SistemaInventario.API.Interfaces;
using SistemaInventario.API.Models;

namespace SistemaInventario.API.Services;

public sealed class InventarioService : IInventarioService
{
    private readonly IInventarioRepository _repository;
    public InventarioService(IInventarioRepository repository) => _repository = repository;

    public List<InventarioSaldo> Listar(string? codigo, string? descripcion, int? idUbicacion, int? idEstado) =>
        _repository.Listar(codigo, descripcion, idUbicacion, idEstado);
}
