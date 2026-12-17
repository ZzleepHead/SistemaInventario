using Microsoft.AspNetCore.Mvc;
using SistemaInventario.Web.Interfaces;

namespace SistemaInventario.Web.Controllers
{
    public class InventarioController : Controller
    {
        private readonly IInventarioService _inventarioService;

        public InventarioController(IInventarioService inventarioService)
        {
            _inventarioService = inventarioService;
        }

        public IActionResult Index(
            string? codigo,
            string? descripcion,
            int? idUbicacion,
            int? idEstado)
        {
            var lista = _inventarioService.Listar(
                codigo,
                descripcion,
                idUbicacion,
                idEstado);

            return View(lista);
        }
    }
}