using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Controllers
{
    [Authorize]
    public class SubcategoriaController : Controller
    {
        private readonly ISubcategoriaService _subcategoriaService;
        private readonly ICategoriaService _categoriaService;

        public SubcategoriaController(
            ISubcategoriaService subcategoriaService,
            ICategoriaService categoriaService)
        {
            _subcategoriaService = subcategoriaService;
            _categoriaService = categoriaService;
        }

        public IActionResult Index()
        {
            var lista = _subcategoriaService.ListarTodas();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            ViewBag.Categorias = _categoriaService.Listar();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Subcategoria subcategoria)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categorias = _categoriaService.Listar();
                return View(subcategoria);
            }

            try
            {
                _subcategoriaService.Registrar(subcategoria);

                TempData["Mensaje"] = "Subcategoría registrada correctamente.";
                TempData["TipoMensaje"] = "success";

                return RedirectToAction(nameof(Index));
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Categorias = _categoriaService.Listar();

                return View(subcategoria);
            }
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var subcategoria = _subcategoriaService.ObtenerPorId(id);

            if (subcategoria == null)
                return NotFound();

            ViewBag.Categorias = _categoriaService.Listar();

            return View(subcategoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Subcategoria subcategoria)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categorias = _categoriaService.Listar();
                return View(subcategoria);
            }

            try
            {
                _subcategoriaService.Actualizar(subcategoria);

                TempData["Mensaje"] = "Subcategoría actualizada correctamente.";
                TempData["TipoMensaje"] = "success";

                return RedirectToAction(nameof(Index));
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Categorias = _categoriaService.Listar();

                return View(subcategoria);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id, bool estado)
        {
            try
            {
                _subcategoriaService.CambiarEstado(id, estado);

                TempData["Mensaje"] = estado
                    ? "Subcategoría activada correctamente."
                    : "Subcategoría desactivada correctamente.";

                TempData["TipoMensaje"] = "success";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                TempData["Mensaje"] = ex.Message;
                TempData["TipoMensaje"] = "danger";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}