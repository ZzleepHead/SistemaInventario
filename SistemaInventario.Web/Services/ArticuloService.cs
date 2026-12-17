using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Services
{
    public class ArticuloService : IArticuloService
    {
        private readonly IArticuloRepository _articuloRepository;

        public ArticuloService(IArticuloRepository articuloRepository)
        {
            _articuloRepository = articuloRepository;
        }

        public List<Articulo> Listar()
        {
            return _articuloRepository.Listar();
        }

        public List<Articulo> ListarPaginado(
            string? codigo,
            string? descripcion,
            int? idCategoria,
            int? idSubcategoria,
            string? tipoProducto,
            bool? estado,
            int numeroPagina,
            int registrosPorPagina,
            out int totalRegistros)
        {
            return _articuloRepository.ListarPaginado(
                codigo,
                descripcion,
                idCategoria,
                idSubcategoria,
                tipoProducto,
                estado,
                numeroPagina,
                registrosPorPagina,
                out totalRegistros
            );
        }

        public Articulo? ObtenerPorId(int id)
        {
            return _articuloRepository.ObtenerPorId(id);
        }

        public bool Registrar(Articulo articulo)
        {
            return _articuloRepository.Registrar(articulo);
        }

        public bool Actualizar(Articulo articulo)
        {
            return _articuloRepository.Actualizar(articulo);
        }

        public bool Eliminar(int id)
        {
            return _articuloRepository.Eliminar(id);
        }
        public string ObtenerSiguienteCodigo()
        {
            return _articuloRepository.ObtenerSiguienteCodigo();
        }
    }
}