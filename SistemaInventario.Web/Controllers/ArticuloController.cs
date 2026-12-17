using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SistemaInventario.Web.Hubs;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Controllers
{
    [Authorize]
    public class ArticuloController : Controller
    {
        private readonly IArticuloService _articuloService;
        private readonly ICatalogoService _catalogoService;
        private readonly IHubContext<InventarioHub> _inventarioHub;
        private readonly ILogger<ArticuloController> _logger;

        public ArticuloController(
            IArticuloService articuloService,
            ICatalogoService catalogoService,
            IHubContext<InventarioHub> inventarioHub,
            ILogger<ArticuloController> logger)
        {
            _articuloService = articuloService;
            _catalogoService = catalogoService;
            _inventarioHub = inventarioHub;
            _logger = logger;
        }

        public IActionResult Index(
            string? codigo,
            string? descripcion,
            int? idCategoria,
            int? idSubcategoria,
            string? tipoProducto,
            bool? estado,
            int numeroPagina = 1,
            int registrosPorPagina = 10)
        {
            // Validar número de página
            if (numeroPagina < 1)
                numeroPagina = 1;

            // Permitir únicamente estos tamaños de página
            int[] tamanosPermitidos = { 10, 25, 50, 100 };

            if (!tamanosPermitidos.Contains(registrosPorPagina))
                registrosPorPagina = 10;

            // Consultar artículos
            var lista = _articuloService.ListarPaginado(
                codigo,
                descripcion,
                idCategoria,
                idSubcategoria,
                tipoProducto,
                estado,
                numeroPagina,
                registrosPorPagina,
                out int totalRegistros
            );

            // Calcular total de páginas
            int totalPaginas = (int)Math.Ceiling(
                (double)totalRegistros / registrosPorPagina
            );

            // Cargar filtros
            ViewBag.Categorias = new SelectList(
                _catalogoService.ListarCategorias(),
                "IdCategoria",
                "Nombre",
                idCategoria
            );

            var subcategorias = idCategoria.HasValue
                ? _catalogoService.ListarSubcategorias(idCategoria.Value)
                : new List<Subcategoria>();

            ViewBag.Subcategorias = new SelectList(
                subcategorias,
                "IdSubcategoria",
                "Nombre",
                idSubcategoria
            );

            // Conservar valores seleccionados
            ViewBag.Codigo = codigo;
            ViewBag.Descripcion = descripcion;
            ViewBag.IdCategoria = idCategoria;
            ViewBag.IdSubcategoria = idSubcategoria;
            ViewBag.TipoProducto = tipoProducto;
            ViewBag.Estado = estado;

            // Información de paginación
            ViewBag.NumeroPagina = numeroPagina;
            ViewBag.RegistrosPorPagina = registrosPorPagina;
            ViewBag.TotalRegistros = totalRegistros;
            ViewBag.TotalPaginas = totalPaginas;

            return View(lista);
        }

        [HttpGet]
        public IActionResult CrearModal()
        {
            CargarCatalogos();

            var articulo = new Articulo
            {
                Codigo = _articuloService.ObtenerSiguienteCodigo()
            };

            return PartialView("CrearArticulo", articulo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Articulo articulo)
        {
            bool esAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

            if (!ModelState.IsValid)
            {
                CargarCatalogos();

                if (esAjax)
                    return PartialView("CrearArticulo", articulo);

                return PartialView("CrearArticulo", articulo);
            }

            try
            {
                bool resultado = _articuloService.Registrar(articulo);

                if (resultado)
                {
                    await NotificarCambioAsync(
                        new
                        {
                            tipo = "ArticuloCreado",
                            mensaje = $"Se registró el artículo {articulo.Codigo}: {articulo.Descripcion}.",
                            idArticulo = articulo.IdArticulo,
                            codigo = articulo.Codigo,
                            descripcion = articulo.Descripcion,
                            fecha = DateTimeOffset.UtcNow
                        });

                    if (esAjax)
                    {
                        return Json(new
                        {
                            success = true,
                            message = "Artículo registrado correctamente."
                        });
                    }

                    TempData["Mensaje"] = "Artículo registrado correctamente.";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError(
                    "",
                    "No se pudo registrar el artículo."
                );
            }
            catch (Exception)
            {
                ModelState.AddModelError(
                    "",
                    "Ocurrió un error al registrar el artículo. Verifica los datos e inténtalo nuevamente."
                );
            }

            CargarCatalogos();

            if (esAjax)
                return PartialView("CrearArticulo", articulo);

            return PartialView("CrearArticulo", articulo);
        }


        [HttpGet]
        public IActionResult ListarSubcategorias(int idCategoria)
        {
            var lista = _catalogoService.ListarSubcategorias(idCategoria);
            return Json(lista);
        }


        [HttpGet]
        public IActionResult Editar(int id)
        {
            var articulo = _articuloService.ObtenerPorId(id);

            if (articulo == null)
            {
                return NotFound();
            }

            CargarCatalogos();

            ViewBag.Subcategorias = new SelectList(
                _catalogoService.ListarSubcategorias(articulo.IdCategoria),
                "IdSubcategoria",
                "Nombre",
                articulo.IdSubcategoria
            );

            return View(articulo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Articulo articulo)
        {
            if (!ModelState.IsValid)
            {
                CargarCatalogos();

                ViewBag.Subcategorias = new SelectList(
                    _catalogoService.ListarSubcategorias(articulo.IdCategoria),
                    "IdSubcategoria",
                    "Nombre",
                    articulo.IdSubcategoria
                );

                return View(articulo);
            }

            bool resultado = _articuloService.Actualizar(articulo);

            if (resultado)
            {
                await NotificarCambioAsync(
                        new
                    {
                        tipo = "ArticuloActualizado",
                        mensaje = $"Se actualizó el artículo {articulo.Codigo}: {articulo.Descripcion}.",
                        idArticulo = articulo.IdArticulo,
                        codigo = articulo.Codigo,
                        descripcion = articulo.Descripcion,
                        fecha = DateTimeOffset.UtcNow
                    });

                TempData["Mensaje"] = "Artículo actualizado correctamente.";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "No se pudo actualizar el artículo.");

            CargarCatalogos();

            ViewBag.Subcategorias = new SelectList(
                _catalogoService.ListarSubcategorias(articulo.IdCategoria),
                "IdSubcategoria",
                "Nombre",
                articulo.IdSubcategoria
            );

            return View(articulo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                bool resultado = _articuloService.Eliminar(id);

                if (resultado)
                {
                    await NotificarCambioAsync(
                        new
                        {
                            tipo = "ArticuloEliminado",
                            mensaje = $"Se eliminó el artículo con identificador {id}.",
                            idArticulo = id,
                            fecha = DateTimeOffset.UtcNow
                        });

                    TempData["Mensaje"] = "Artículo eliminado correctamente.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }

        private async Task NotificarCambioAsync(object evento)
        {
            try
            {
                await _inventarioHub.Clients.All.SendAsync("InventarioActualizado", evento);
            }
            catch (Exception ex)
            {
                // La persistencia ya terminó; una falla de notificación no debe
                // reportar falsamente que el alta, edición o eliminación falló.
                _logger.LogWarning(ex, "No se pudo emitir la notificación de cambio de artículo.");
            }
        }

        private void CargarCatalogos()
        {
            ViewBag.Categorias = new SelectList(
                _catalogoService.ListarCategorias(),
                "IdCategoria",
                "Nombre"
            );

            ViewBag.UnidadesMedida = new SelectList(
                _catalogoService.ListarUnidadesMedida(),
                "IdUM",
                "Nombre"
            );
        }
    }
}
