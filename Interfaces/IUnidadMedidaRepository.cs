using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IUnidadMedidaRepository
    {
        List<UnidadMedida> ListarTodas();

        UnidadMedida? ObtenerPorId(int id);

        bool Registrar(UnidadMedida unidad);

        bool Actualizar(UnidadMedida unidad);

        bool CambiarEstado(int id, bool estado);
    }
}