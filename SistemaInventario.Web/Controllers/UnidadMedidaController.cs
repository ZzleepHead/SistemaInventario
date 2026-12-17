using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Controllers
{
    [Authorize]
    public class UnidadMedidaController : Controller
    {
        private readonly IUnidadMedidaService _service;

        public UnidadMedidaController(IUnidadMedidaService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var unidades = _service.ListarTodas();
            return View(unidades);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(UnidadMedida unidad)
        {
            if (!ModelState.IsValid)
                return View(unidad);

            try
            {
                _service.Registrar(unidad);

                TempData["Mensaje"] = "Unidad de medida registrada correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(unidad);
            }
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var unidad = _service.ObtenerPorId(id);

            if (unidad == null)
            {
                TempData["Error"] = "La unidad de medida no existe.";
                return RedirectToAction(nameof(Index));
            }

            return View(unidad);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(UnidadMedida unidad)
        {
            if (!ModelState.IsValid)
                return View(unidad);

            try
            {
                _service.Actualizar(unidad);

                TempData["Mensaje"] = "Unidad de medida actualizada correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(unidad);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id, bool estado)
        {
            try
            {
                _service.CambiarEstado(id, estado);

                TempData["Mensaje"] = estado
                    ? "Unidad de medida activada correctamente."
                    : "Unidad de medida desactivada correctamente.";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}