
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Services
{
    public class RecepcionService : IRecepcionService
    {
        private readonly IRecepcionRepository _repository;

        public RecepcionService(IRecepcionRepository repository)
        {
            _repository = repository;
        }

        public int Registrar(Recepcion recepcion)
        {
            if (recepcion.IdProveedor == null || recepcion.IdProveedor <= 0)
                throw new ArgumentException("Debe seleccionar un proveedor válido.");

            if (recepcion.TipoRecepcion != "LOCAL" &&
                recepcion.TipoRecepcion != "IMPORTADA")
                throw new ArgumentException("El tipo de recepción no es válido.");

            if (recepcion.IdUbicacionRecepcion <= 0)
                throw new ArgumentException("Debe seleccionar una ubicación válida.");

            if (recepcion.TipoRecepcion == "IMPORTADA")
            {
                if (string.IsNullOrWhiteSpace(recepcion.NumeroEntrega) ||
                    recepcion.NumeroEntrega.Length != 9 ||
                    !recepcion.NumeroEntrega.All(char.IsDigit))
                    throw new ArgumentException(
                        "El número de entrega debe contener exactamente 9 dígitos.");
            }

            if (recepcion.TipoRecepcion == "LOCAL" &&
                !string.IsNullOrWhiteSpace(recepcion.NumeroEntrega))
                throw new ArgumentException(
                    "La recepción local no utiliza número de entrega.");

            return _repository.Registrar(recepcion);
        }


        public int RegistrarCompleta(RegistrarRecepcion modelo)
        {
            if (modelo == null || modelo.Recepcion == null)
                throw new ArgumentException("Los datos de la recepción son obligatorios.");

            var recepcion = modelo.Recepcion;

            if (recepcion.IdOrdenCompra <= 0)
                throw new ArgumentException("Debe seleccionar una orden de compra válida.");

            if (recepcion.IdProveedor == null || recepcion.IdProveedor <= 0)
                throw new ArgumentException("Debe seleccionar un proveedor válido.");

            if (recepcion.TipoRecepcion != "LOCAL" &&
                recepcion.TipoRecepcion != "IMPORTADA")
                throw new ArgumentException("El tipo de recepción no es válido.");

            if (recepcion.IdUbicacionRecepcion <= 0)
                throw new ArgumentException("Debe seleccionar una ubicación válida.");

            if (recepcion.TipoRecepcion == "IMPORTADA")
            {
                if (string.IsNullOrWhiteSpace(recepcion.NumeroEntrega) ||
                    recepcion.NumeroEntrega.Length != 9 ||
                    !recepcion.NumeroEntrega.All(char.IsDigit))
                {
                    throw new ArgumentException(
                        "El número de entrega debe contener exactamente 9 dígitos.");
                }
            }

            if (recepcion.TipoRecepcion == "LOCAL" &&
                !string.IsNullOrWhiteSpace(recepcion.NumeroEntrega))
            {
                throw new ArgumentException(
                    "La recepción local no utiliza número de entrega.");
            }

            if (modelo.Detalles == null || !modelo.Detalles.Any())
                throw new ArgumentException("Debe registrar al menos un artículo.");

            foreach (var detalle in modelo.Detalles)
            {
                if (detalle.IdDetalleOrden <= 0)
                    throw new ArgumentException("Existe un artículo de orden no válido.");

                if (detalle.IdUM <= 0)
                    throw new ArgumentException("Debe seleccionar una unidad válida.");

                if (detalle.CantidadRecibida <= 0)
                    throw new ArgumentException(
                        "Todas las cantidades recibidas deben ser mayores que cero.");

                if (detalle.Observacion?.Length > 200)
                    throw new ArgumentException(
                        "La observación de un detalle no puede superar 200 caracteres.");
            }

            if (modelo.Detalles
                .GroupBy(d => d.IdDetalleOrden)
                .Any(g => g.Count() > 1))
            {
                throw new ArgumentException(
                    "No se permite repetir un artículo de la misma orden.");
            }

            return _repository.RegistrarCompleta(modelo);
        }


        public void AgregarDetalle(DetalleRecepcion detalle)
        {
            if (detalle.IdRecepcion <= 0)
                throw new ArgumentException("La recepción no es válida.");

            if (detalle.IdDetalleOrden <= 0)
                throw new ArgumentException("Debe seleccionar un artículo de la orden.");

            if (detalle.IdUM <= 0)
                throw new ArgumentException("Debe seleccionar una unidad válida.");

            if (detalle.CantidadRecibida <= 0)
                throw new ArgumentException("La cantidad recibida debe ser mayor que cero.");

            _repository.AgregarDetalle(detalle);
        }

        public void Anular(int idRecepcion)
        {
            if (idRecepcion <= 0)
                throw new ArgumentException("La recepción indicada no es válida.");

            _repository.Anular(idRecepcion);
        }
    }
}
