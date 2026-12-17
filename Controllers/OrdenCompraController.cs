using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Controllers
{
    [Authorize]
    public class OrdenCompraController : Controller
    {
        private readonly IOrdenCompraService _ordenCompraService;
        private readonly IProveedorService _proveedorService;
        private readonly IDetalleOrdenCompraService _detalleOrdenCompraService;
        private readonly IArticuloService _articuloService;
        private readonly IUnidadMedidaService _unidadMedidaService;

        public OrdenCompraController(
        IOrdenCompraService ordenCompraService,
        IProveedorService proveedorService,
        IDetalleOrdenCompraService detalleOrdenCompraService,
        IArticuloService articuloService,
        IUnidadMedidaService unidadMedidaService)
        {
            _ordenCompraService = ordenCompraService;
            _proveedorService = proveedorService;
            _detalleOrdenCompraService = detalleOrdenCompraService;
            _articuloService = articuloService;
            _unidadMedidaService = unidadMedidaService;
        }

        private void CargarProveedores()
        {
            var proveedores = _proveedorService.ListarTodos()
                .Where(p => p.Estado)
                .ToList();

            ViewBag.Proveedores = proveedores;
        }
        private void CargarCatalogosDetalle()
        {
            var articulos = _articuloService.Listar()
                .Where(a => a.Estado)
                .OrderBy(a => a.Descripcion)
                .ToList();

            var unidades = _unidadMedidaService.ListarTodas()
                .Where(u => u.Estado)
                .OrderBy(u => u.Nombre)
                .ToList();

            ViewBag.Articulos = articulos;
            ViewBag.UnidadesMedida = unidades;
        }
        [HttpGet]
        public IActionResult Index(OrdenCompraFiltro filtro)
        {
            // Configurar paginación
            filtro.Pagina = filtro.Pagina < 1 ? 1 : filtro.Pagina;
            filtro.RegistrosPorPagina = 10;

            // Consultar órdenes con filtros
            var resultado = _ordenCompraService.ListarFiltrado(filtro);

            // Cargar proveedores para el selector
            CargarProveedores();

            // Enviar información a la vista
            ViewBag.Filtro = filtro;

            return View(resultado);
        }
        [HttpGet]
        public IActionResult Detalle(int id)
        {
            if (id <= 0)
                return BadRequest();

            CargarCatalogosDetalle();

            ViewBag.IdOrdenCompra = id;

            var detalles = _detalleOrdenCompraService.ListarPorOrden(id);

            return View(detalles);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AgregarDetalle(DetalleOrdenCompra detalle)
        {
            TempData["Mensaje"] =
                $"Datos recibidos: Orden={detalle.IdOrdenCompra}, " +
                $"Artículo={detalle.IdArticulo}, " +
                $"Unidad={detalle.IdUM}, " +
                $"Cantidad={detalle.CantidadSolicitada}, " +
                $"Precio={detalle.PrecioUnitario}";

            try
            {
                _detalleOrdenCompraService.Agregar(detalle);

                TempData["Mensaje"] = "Artículo agregado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Detalle),
                new { id = detalle.IdOrdenCompra });
        }

        // GET: Mostrar formulario
        [HttpGet]
        public IActionResult Crear()
        {
            CargarProveedores();

            return View();
        }

        // POST: Registrar orden de compra
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(OrdenCompra ordenCompra)
        {
            if (!ModelState.IsValid)
            {
                CargarProveedores();
                return View(ordenCompra);
            }

            try
            {
                int id = _ordenCompraService.Registrar(ordenCompra);

                TempData["Mensaje"] = "Orden de compra registrada correctamente.";

                return RedirectToAction(nameof(Crear));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                CargarProveedores();

                return View(ordenCompra);
            }
        }
    }
}