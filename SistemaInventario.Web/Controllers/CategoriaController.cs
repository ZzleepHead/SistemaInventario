
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Controllers
{
    [Authorize]
    public class CategoriaController : Controller
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriaController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        public IActionResult Index()
        {
            var categorias = _categoriaService.Listar();
            return View(categorias);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Categoria categoria)
        {
            if (!ModelState.IsValid)
                return View(categoria);

            try
            {
                _categoriaService.Registrar(categoria);
                TempData["Mensaje"] = "Categoría registrada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(categoria);
            }
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var categoria = _categoriaService.Listar()
                .FirstOrDefault(c => c.IdCategoria == id);

            if (categoria == null)
                return NotFound();

            return View(categoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Categoria categoria)
        {
            if (!ModelState.IsValid)
                return View(categoria);

            try
            {
                _categoriaService.Actualizar(categoria);
                TempData["Mensaje"] = "Categoría actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(categoria);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id, bool estado)
        {
            try
            {
                _categoriaService.CambiarEstado(id, estado);

                TempData["Mensaje"] = estado
                    ? "Categoría activada correctamente."
                    : "Categoría desactivada correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
