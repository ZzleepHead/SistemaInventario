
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
            IHubContext<InventarioHub> inventarioHub)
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

                await _inventarioHub.Clients.All.SendAsync(
                    "InventarioActualizado",
                    new
                    {
                        idRecepcion,
                        mensaje = "Se registró una recepción y el inventario fue actualizado.",
                        fecha = DateTimeOffset.UtcNow
                    });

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
