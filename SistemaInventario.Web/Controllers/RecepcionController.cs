using Microsoft.AspNetCore.Mvc;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Controllers;

public class RecepcionController : Controller
{
    private readonly IRecepcionListadoService _listadoService;
    private readonly IRecepcionDetalleService _detalleService;
    private readonly IDetalleOrdenCompraService _detalleOrdenService;
    private readonly IOrdenCompraService _ordenCompraService;
    private readonly IUbicacionService _ubicacionService;
    private readonly IUnidadRecepcionService _unidadRecepcionService;
    private readonly IRecepcionService _recepcionService;
    private readonly IInventarioNotificationPublisher _notificationPublisher;

    public RecepcionController(
        IRecepcionListadoService listadoService,
        IRecepcionDetalleService detalleService,
        IDetalleOrdenCompraService detalleOrdenService,
        IOrdenCompraService ordenCompraService,
        IUbicacionService ubicacionService,
        IUnidadRecepcionService unidadRecepcionService,
        IRecepcionService recepcionService,
        IInventarioNotificationPublisher notificationPublisher)
    {
        _listadoService = listadoService;
        _detalleService = detalleService;
        _detalleOrdenService = detalleOrdenService;
        _ordenCompraService = ordenCompraService;
        _ubicacionService = ubicacionService;
        _unidadRecepcionService = unidadRecepcionService;
        _recepcionService = recepcionService;
        _notificationPublisher = notificationPublisher;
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
            numeroRecepcion, numeroOrden, idProveedor, tipoRecepcion,
            estado, fechaDesde, fechaHasta);
        return View(recepciones);
    }

    public IActionResult Crear()
    {
        ViewBag.OrdenesCompra = _ordenCompraService.ListarDisponiblesParaRecepcion();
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

        var modelo = new RegistrarRecepcion
        {
            Recepcion = new Recepcion
            {
                IdOrdenCompra = orden.IdOrdenCompra,
                IdProveedor = orden.IdProveedor,
                TipoRecepcion = "LOCAL"
            },
            Detalles = []
        };

        ViewBag.OrdenCompra = orden;
        ViewBag.DetallesOrden = _detalleOrdenService.ListarPorOrden(id);
        ViewBag.UbicacionesRecepcion = _ubicacionService.ListarUbicacionesRecepcion();
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarCompleta(
        RegistrarRecepcion modelo,
        CancellationToken cancellationToken)
    {
        try
        {
            var idRecepcion = _recepcionService.RegistrarCompleta(modelo);
            await _notificationPublisher.PublicarActualizacionAsync(
                "Se registró una recepción y cambió el inventario.",
                idRecepcion,
                cancellationToken);

            TempData["Mensaje"] = "Recepción registrada correctamente.";
            return RedirectToAction(nameof(Detalle), new { id = idRecepcion });
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            var orden = _ordenCompraService.ListarDisponiblesParaRecepcion()
                .FirstOrDefault(o => o.IdOrdenCompra == modelo.Recepcion.IdOrdenCompra);

            if (orden == null)
                return RedirectToAction(nameof(Crear));

            ViewBag.OrdenCompra = orden;
            ViewBag.DetallesOrden = _detalleOrdenService.ListarPorOrden(orden.IdOrdenCompra);
            ViewBag.UbicacionesRecepcion = _ubicacionService.ListarUbicacionesRecepcion();
            return View("Seleccionar", modelo);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Anular(int id, CancellationToken cancellationToken)
    {
        try
        {
            _recepcionService.Anular(id);
            await _notificationPublisher.PublicarActualizacionAsync(
                "Se anuló una recepción y cambió el inventario.",
                id,
                cancellationToken);
            TempData["Mensaje"] = "Recepción anulada correctamente.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult UnidadesPorArticulo(int idArticulo)
    {
        if (idArticulo <= 0)
            return BadRequest("Artículo no válido.");

        return Json(_unidadRecepcionService.ListarPorArticulo(idArticulo));
    }

    public IActionResult Detalle(int id)
    {
        if (id <= 0)
            return BadRequest();

        ViewBag.IdRecepcion = id;
        return View(_detalleService.ListarPorRecepcion(id));
    }
}
