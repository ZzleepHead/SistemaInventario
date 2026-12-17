
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Services
{
    public class RecepcionListadoService : IRecepcionListadoService
    {
        private readonly IRecepcionListadoRepository _repository;

        public RecepcionListadoService(
            IRecepcionListadoRepository repository)
        {
            _repository = repository;
        }

        public List<Recepcion> Listar(
            string? numeroRecepcion,
            string? numeroOrden,
            int? idProveedor,
            string? tipoRecepcion,
            string? estado,
            DateTime? fechaDesde,
            DateTime? fechaHasta)
        {
            if (fechaDesde.HasValue &&
                fechaHasta.HasValue &&
                fechaDesde.Value.Date > fechaHasta.Value.Date)
            {
                throw new ArgumentException(
                    "La fecha desde no puede ser mayor que la fecha hasta.");
            }

            return _repository.Listar(
                numeroRecepcion,
                numeroOrden,
                idProveedor,
                tipoRecepcion,
                estado,
                fechaDesde,
                fechaHasta
            );
        }
    }
}
