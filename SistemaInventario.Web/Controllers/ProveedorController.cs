using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;
using System.Linq;

namespace SistemaInventario.Web.Controllers
{
    [Authorize]
    public class ProveedorController : Controller
    {
        private readonly IProveedorService _service;

        public ProveedorController(IProveedorService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var proveedores = _service.ListarTodos();
            return View(proveedores);
        }
        [HttpGet]
        public IActionResult Crear()
        {
            var proveedor = new Proveedor
            {
                TipoProveedor = "LOCAL",
                Pais = "PERU"
            };

            return View(proveedor);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Proveedor proveedor)
        {
            // Validaciones según el tipo de proveedor
            if (proveedor.TipoProveedor == "LOCAL")
            {
                if (string.IsNullOrWhiteSpace(proveedor.RUC) ||
                    proveedor.RUC.Length != 11 ||
                    !proveedor.RUC.All(char.IsDigit))
                {
                    ModelState.AddModelError(
                        nameof(proveedor.RUC),
                        "El RUC debe contener exactamente 11 dígitos."
                    );
                }

                proveedor.IdentificacionFiscal = null;
            }
            else if (proveedor.TipoProveedor == "INTERNACIONAL")
            {
                if (string.IsNullOrWhiteSpace(proveedor.IdentificacionFiscal))
                {
                    ModelState.AddModelError(
                        nameof(proveedor.IdentificacionFiscal),
                        "La identificación fiscal es obligatoria."
                    );
                }

                proveedor.RUC = null;
            }
            else
            {
                ModelState.AddModelError(
                    nameof(proveedor.TipoProveedor),
                    "Selecciona un tipo de proveedor válido."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(proveedor);
            }

            try
            {
                _service.Registrar(proveedor);

                TempData["Mensaje"] = "Proveedor registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    ModelState.AddModelError(
                        "",
                        "El RUC o la identificación fiscal ya se encuentra registrado."
                    );
                }
                else
                {
                    ModelState.AddModelError("", ex.Message);
                }

                return View(proveedor);
            }
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var proveedor = _service.ObtenerPorId(id);

            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Proveedor proveedor)
        {
            // Validaciones según el tipo de proveedor
            if (proveedor.TipoProveedor == "LOCAL")
            {
                if (string.IsNullOrWhiteSpace(proveedor.RUC) ||
                    proveedor.RUC.Length != 11 ||
                    !proveedor.RUC.All(char.IsDigit))
                {
                    ModelState.AddModelError(
                        nameof(proveedor.RUC),
                        "El RUC debe contener exactamente 11 dígitos."
                    );
                }

                proveedor.IdentificacionFiscal = null;
            }
            else if (proveedor.TipoProveedor == "INTERNACIONAL")
            {
                if (string.IsNullOrWhiteSpace(proveedor.IdentificacionFiscal))
                {
                    ModelState.AddModelError(
                        nameof(proveedor.IdentificacionFiscal),
                        "La identificación fiscal es obligatoria."
                    );
                }

                proveedor.RUC = null;
            }
            else
            {
                ModelState.AddModelError(
                    nameof(proveedor.TipoProveedor),
                    "Selecciona un tipo de proveedor válido."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(proveedor);
            }

            try
            {
                _service.Actualizar(proveedor);

                TempData["Mensaje"] = "Proveedor actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    ModelState.AddModelError(
                        "",
                        "El RUC o la identificación fiscal ya se encuentra registrado."
                    );
                }
                else
                {
                    ModelState.AddModelError("", ex.Message);
                }

                return View(proveedor);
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
                    ? "Proveedor activado correctamente."
                    : "Proveedor desactivado correctamente.";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

    }
}