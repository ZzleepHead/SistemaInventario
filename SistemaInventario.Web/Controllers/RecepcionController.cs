
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SistemaInventario.Web.Hubs;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;
using SistemaInventario.Web.Services;

namespace SistemaInventario.Web.Controllers
{
    [Authorize]
    public class RecepcionController : Controller
    {
        private readonly IRecepcionListadoService _listadoService;
        private readonly IRecepcionDetalleService _detalleService;
        private readonly IDetalleOrdenCompraService _detalleOrdenService;
        private readonly IProveedorService _proveedorService;
        private readonly IUnidadMedidaService _unidadMedidaService;
        private readonly IOrdenCompraService _ordenCompraService;
        private readonly IUbicacionService _ubicacionService;
        private readonly IUnidadRecepcionService _unidadRecepcionService;
        private readonly IRecepcionService _recepcionService;
        private readonly IHubContext<InventarioHub> _inventarioHub;
        private readonly IInventarioService _inventarioService;
        private readonly ILogger<RecepcionController> _logger;

        public RecepcionController(
            IRecepcionListadoService listadoService,
            IRecepcionDetalleService detalleService,
            IDetalleOrdenCompraService detalleOrdenService,
            IProveedorService proveedorService,
            IUnidadMedidaService unidadMedidaService,
            IOrdenCompraService ordenCompraService,
            IUbicacionService ubicacionService,
            IUnidadRecepcionService unidadRecepcionService,
            IRecepcionService recepcionService,
            IHubContext<InventarioHub> inventarioHub,
            IInventarioService inventarioService,
            ILogger<RecepcionController> logger)
        {
            _listadoService = listadoService;
            _detalleService = detalleService;
            _detalleOrdenService = detalleOrdenService;
            _proveedorService = proveedorService;
            _unidadMedidaService = unidadMedidaService;
            _ordenCompraService = ordenCompraService;
            _ubicacionService = ubicacionService;
            _unidadRecepcionService = unidadRecepcionService;
            _recepcionService = recepcionService;
            _inventarioHub = inventarioHub;
            _inventarioService = inventarioService;
            _logger = logger;
        }

        public IActionResult Index(
            string? numeroRecepcion,
            string? numeroOrden,
            int? idProveedor,
            string? tipoRecepcion,
            string? estado,
            DateTime? fechaDesde,
            DateTime? fechaHasta)
        {
            var recepciones = _listadoService.Listar(
                numeroRecepcion,
                numeroOrden,
                idProveedor,
                tipoRecepcion,
                estado,
                fechaDesde,
                fechaHasta
            );

            return View(recepciones);
        }

        public IActionResult Crear()
        {
            var ordenes = _ordenCompraService.ListarDisponiblesParaRecepcion();

            ViewBag.OrdenesCompra = ordenes;

            return View();
        }

        public IActionResult Seleccionar(int id)
        {
            if (id <= 0)
                return BadRequest();

            var orden = _ordenCompraService.ListarDisponiblesParaRecepcion()
                .FirstOrDefault(o => o.IdOrdenCompra == id);

            if (orden == null)
            {
                TempData["Error"] = "La orden no existe o ya no está disponible para recepción.";
                return RedirectToAction(nameof(Crear));
            }

            var detalles = _detalleOrdenService.ListarPorOrden(id);

            var modelo = new RegistrarRecepcion
            {
                Recepcion = new Recepcion
                {
                    IdOrdenCompra = orden.IdOrdenCompra,
                    IdProveedor = orden.IdProveedor,
                    TipoRecepcion = "LOCAL"
                },
                Detalles = new List<DetalleRecepcion>()
            };

            ViewBag.OrdenCompra = orden;
            ViewBag.DetallesOrden = detalles;
            ViewBag.UbicacionesRecepcion =
                 _ubicacionService.ListarUbicacionesRecepcion();

            return View(modelo);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarCompleta(RegistrarRecepcion modelo)
        {
            try
            {
                int idRecepcion = _recepcionService.RegistrarCompleta(modelo);

                // La recepción ya fue confirmada por SQL Server. Los errores de SignalR
                // no deben convertir una operación exitosa en un falso error para el usuario.
                try
                {
                    await _inventarioHub.Clients.All.SendAsync(
                        "InventarioActualizado",
                        new
                        {
                            tipo = "RecepcionRegistrada",
                            idRecepcion,
                            mensaje = "Se registró una recepción y el inventario fue actualizado.",
                            fecha = DateTimeOffset.UtcNow
                        });

                    // Avisar si, después de la operación, todavía existen artículos bajo
                    // su stock mínimo. La consulta usa el mismo procedimiento de inventario.
                    var articulosStockBajo = _inventarioService
                        .Listar(null, null, null, null)
                        .Where(x => string.Equals(
                            x.SituacionStock,
                            "STOCK BAJO",
                            StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    if (articulosStockBajo.Count > 0)
                    {
                        var resumen = string.Join(
                            ", ",
                            articulosStockBajo.Take(3).Select(x => $"{x.Codigo} - {x.Descripcion}"));

                        var restantes = articulosStockBajo.Count - 3;
                        var sufijo = restantes > 0 ? $" y {restantes} más" : string.Empty;

                        await _inventarioHub.Clients.All.SendAsync(
                            "InventarioActualizado",
                            new
                            {
                                tipo = "StockMinimo",
                                mensaje = $"Alerta de stock mínimo: {articulosStockBajo.Count} artículo(s) requieren reposición. {resumen}{sufijo}.",
                                cantidadArticulos = articulosStockBajo.Count,
                                fecha = DateTimeOffset.UtcNow
                            });
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        ex,
                        "La recepción {IdRecepcion} se registró, pero no se pudieron emitir las notificaciones SignalR.",
                        idRecepcion);
                }

                TempData["Mensaje"] = "Recepción registrada correctamente.";

                return RedirectToAction(nameof(Detalle), new { id = idRecepcion });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                var orden = _ordenCompraService.ListarDisponiblesParaRecepcion()
                    .FirstOrDefault(o => o.IdOrdenCompra == modelo.Recepcion.IdOrdenCompra);

                if (orden == null)
                {
                    return RedirectToAction(nameof(Crear));
                }

                ViewBag.OrdenCompra = orden;
                ViewBag.DetallesOrden =
                    _detalleOrdenService.ListarPorOrden(orden.IdOrdenCompra);

                ViewBag.UbicacionesRecepcion =
                    _ubicacionService.ListarUbicacionesRecepcion();

                return View("Seleccionar", modelo);
            }
        }



        [HttpGet]
        public IActionResult UnidadesPorArticulo(int idArticulo)
        {
            if (idArticulo <= 0)
                return BadRequest("Artículo no válido.");

            var unidades = _unidadRecepcionService.ListarPorArticulo(idArticulo);

            return Json(unidades);
        }

        public IActionResult Detalle(int id)
        {
            if (id <= 0)
                return BadRequest();

            var detalles = _detalleService.ListarPorRecepcion(id);

            ViewBag.IdRecepcion = id;

            return View(detalles);
        }
    }
}
