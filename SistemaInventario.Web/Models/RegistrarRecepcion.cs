
using System.Collections.Generic;

namespace SistemaInventario.Web.Models
{
    public class RegistrarRecepcion
    {
        public Recepcion Recepcion { get; set; } = new();

        public List<DetalleRecepcion> Detalles { get; set; } = new();
    }
}
