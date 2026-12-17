using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IArticuloRepository
    {
        List<Articulo> Listar();

        Articulo? ObtenerPorId(int id);

        bool Registrar(Articulo articulo);

        bool Actualizar(Articulo articulo);

        bool Eliminar(int id);

        string ObtenerSiguienteCodigo();

        List<Articulo> ListarPaginado(

        string? codigo,
        string? descripcion,
        int? idCategoria,
        int? idSubcategoria,
         string? tipoProducto,
        bool? estado,
        int numeroPagina,
        int registrosPorPagina,
        out int totalRegistros
);

    }
}
