using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IProveedorService
    {
        List<Proveedor> ListarTodos();

        Proveedor? ObtenerPorId(int id);

        bool Registrar(Proveedor proveedor);

        bool Actualizar(Proveedor proveedor);

        bool CambiarEstado(int id, bool estado);
    }
}