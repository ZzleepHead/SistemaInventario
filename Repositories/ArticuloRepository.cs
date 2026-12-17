using Microsoft.Data.SqlClient;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;
using System.Data;

namespace SistemaInventario.Web.Repositories
{
    public class ArticuloRepository : IArticuloRepository
    {
        private readonly DbConnection _dbConnection;

        public ArticuloRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public List<Articulo> Listar()
        {
            var lista = new List<Articulo>();

            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand("SP_ListarArticulos", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Articulo
                {
                    IdArticulo = Convert.ToInt32(dr["IdArticulo"]),
                    Codigo = dr["Codigo"].ToString()!,
                    Descripcion = dr["Descripcion"].ToString()!,
                    IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                    NombreCategoria = dr["NombreCategoria"].ToString()!,
                    IdUMBase = Convert.ToInt32(dr["IdUMBase"]),
                    StockMinimo = Convert.ToInt32(dr["StockMinimo"]),
                    TipoProducto = dr["TipoProducto"].ToString()!,
                    Estado = Convert.ToBoolean(dr["Estado"]),
                    FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                });
            }

            return lista;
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
            var lista = new List<Articulo>();
            totalRegistros = 0;

            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand("SP_ListarArticulos", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Codigo", SqlDbType.NVarChar, 60).Value =
                string.IsNullOrWhiteSpace(codigo) ? DBNull.Value : codigo.Trim();

            cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 400).Value =
                string.IsNullOrWhiteSpace(descripcion) ? DBNull.Value : descripcion.Trim();

            cmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value =
                idCategoria ?? (object)DBNull.Value;

            cmd.Parameters.Add("@IdSubcategoria", SqlDbType.Int).Value =
                idSubcategoria ?? (object)DBNull.Value;

            cmd.Parameters.Add("@TipoProducto", SqlDbType.NVarChar, 20).Value =
                string.IsNullOrWhiteSpace(tipoProducto) ? DBNull.Value : tipoProducto;

            cmd.Parameters.Add("@Estado", SqlDbType.Bit).Value =
                estado.HasValue ? estado.Value : DBNull.Value;

            cmd.Parameters.Add("@NumeroPagina", SqlDbType.Int).Value = numeroPagina;
            cmd.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value = registrosPorPagina;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                totalRegistros = Convert.ToInt32(dr["TotalRegistros"]);

                lista.Add(new Articulo
                {
                    IdArticulo = Convert.ToInt32(dr["IdArticulo"]),
                    Codigo = dr["Codigo"].ToString()!,
                    Descripcion = dr["Descripcion"].ToString()!,
                    IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                    NombreCategoria = dr["NombreCategoria"].ToString()!,
                    IdSubcategoria = dr["IdSubcategoria"] == DBNull.Value
                        ? 0
                        : Convert.ToInt32(dr["IdSubcategoria"]),
                    NombreSubcategoria = dr["NombreSubcategoria"] == DBNull.Value
                        ? ""
                        : dr["NombreSubcategoria"].ToString()!,
                    IdUMBase = Convert.ToInt32(dr["IdUMBase"]),
                    NombreUM = dr["NombreUM"].ToString()!,
                    StockMinimo = Convert.ToInt32(dr["StockMinimo"]),
                    TipoProducto = dr["TipoProducto"].ToString()!,
                    Estado = Convert.ToBoolean(dr["Estado"]),
                    FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                });
            }

            return lista;
        }


        public Articulo? ObtenerPorId(int id)
        {
            Articulo? articulo = null;

            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_ObtenerArticuloPorId", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdArticulo", SqlDbType.Int).Value = id;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                articulo = new Articulo
                {
                    IdArticulo = Convert.ToInt32(dr["IdArticulo"]),
                    Codigo = dr["Codigo"].ToString()!,
                    Descripcion = dr["Descripcion"].ToString()!,
                    IdCategoria = Convert.ToInt32(dr["IdCategoria"]),

                    IdSubcategoria = dr["IdSubcategoria"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(dr["IdSubcategoria"]),

                    IdUMBase = Convert.ToInt32(dr["IdUMBase"]),
                    StockMinimo = Convert.ToInt32(dr["StockMinimo"]),
                    TipoProducto = dr["TipoProducto"].ToString()!,
                    Estado = Convert.ToBoolean(dr["Estado"]),
                    FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                    NombreCategoria = dr["NombreCategoria"].ToString()!,
                    NombreSubcategoria = dr["NombreSubcategoria"] == DBNull.Value
                        ? string.Empty
                        : dr["NombreSubcategoria"].ToString()!,
                    NombreUM = dr["NombreUM"].ToString()!
                };
            }

            return articulo;
        }



        public bool Registrar(Articulo articulo)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_RegistrarArticulo", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 400).Value =
                articulo.Descripcion;

            cmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value =
                articulo.IdCategoria;

            cmd.Parameters.Add("@IdSubcategoria", SqlDbType.Int).Value =
                articulo.IdSubcategoria.HasValue
                        ? articulo.IdSubcategoria.Value
                        : DBNull.Value;

            cmd.Parameters.Add("@IdUMBase", SqlDbType.Int).Value =
                articulo.IdUMBase;

            cmd.Parameters.Add("@StockMinimo", SqlDbType.Int).Value =
                articulo.StockMinimo;

            cmd.Parameters.Add("@TipoProducto", SqlDbType.NVarChar, 20).Value =
                articulo.TipoProducto;

            cn.Open();

            object? resultado = cmd.ExecuteScalar();

            if (resultado == null || resultado == DBNull.Value)
            {
                throw new Exception("No se pudo obtener el código del artículo generado.");
            }

            articulo.Codigo = resultado.ToString()!;

            return true;
        }

        public bool Actualizar(Articulo articulo)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_ActualizarArticulo", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdArticulo", SqlDbType.Int).Value =
                articulo.IdArticulo;

            cmd.Parameters.Add("@Codigo", SqlDbType.NVarChar, 60).Value =
                articulo.Codigo;

            cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 400).Value =
                articulo.Descripcion;

            cmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value =
                articulo.IdCategoria;

            cmd.Parameters.Add("@IdSubcategoria", SqlDbType.Int).Value =
                articulo.IdSubcategoria.HasValue
                    ? articulo.IdSubcategoria.Value
                    : DBNull.Value;

            cmd.Parameters.Add("@IdUMBase", SqlDbType.Int).Value =
                articulo.IdUMBase;

            cmd.Parameters.Add("@StockMinimo", SqlDbType.Int).Value =
                articulo.StockMinimo;

            cmd.Parameters.Add("@TipoProducto", SqlDbType.NVarChar, 20).Value =
                articulo.TipoProducto;

            cmd.Parameters.Add("@Estado", SqlDbType.Bit).Value =
                articulo.Estado;

            cn.Open();

            cmd.ExecuteNonQuery();

            return true;
        }

        public bool Eliminar(int id)
        {
        
            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_EliminarArticulo", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdArticulo", SqlDbType.Int).Value = id;

            cn.Open();

            cmd.ExecuteNonQuery();

            return true;
        }

        public string ObtenerSiguienteCodigo()
        {
            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(@"SELECT
            ISNULL( MAX(TRY_CONVERT(BIGINT, SUBSTRING(Codigo, 4, 20))), 0) + 1
            FROM dbo.Articulos
            WHERE Codigo LIKE 'ART%' AND TRY_CONVERT(BIGINT, SUBSTRING(Codigo, 4, 20)) IS NOT NULL;
            ", cn);

            cn.Open();

            object? resultado = cmd.ExecuteScalar();

            long siguiente = Convert.ToInt64(resultado);

            return "ART" + siguiente.ToString("D6");
        }

    }
}
