
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IRecepcionRepository
    {
        int Registrar(Recepcion recepcion);

        void AgregarDetalle(DetalleRecepcion detalle);

        void Anular(int idRecepcion);

        int RegistrarCompleta(RegistrarRecepcion modelo);
    }
}
