using Microsoft.AspNetCore.Mvc;
using SistemaInventario.Web.ApiClients;

namespace SistemaInventario.Web.Controllers;

public class InventarioController : Controller
{
    private readonly IInventarioApiClient _inventarioApi;

    public InventarioController(IInventarioApiClient inventarioApi)
    {
        _inventarioApi = inventarioApi;
    }

    public async Task<IActionResult> Index(
        string? codigo,
        string? descripcion,
        int? idUbicacion,
        int? idEstado,
        CancellationToken cancellationToken)
    {
        try
        {
            var lista = await _inventarioApi.ListarAsync(
                codigo, descripcion, idUbicacion, idEstado, cancellationToken);

            ViewBag.ApiDisponible = true;
            return View(lista.ToList());
        }
        catch (HttpRequestException)
        {
            ViewBag.ApiDisponible = false;
            ViewBag.ErrorApi = "No se pudo conectar con el servicio de inventario. Verifique que la API esté ejecutándose.";
            return View(new List<SistemaInventario.Web.Models.InventarioSaldo>());
        }
    }
}
