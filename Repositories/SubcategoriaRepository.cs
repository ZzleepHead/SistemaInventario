
using Microsoft.Data.SqlClient;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;
using System.Data;

namespace SistemaInventario.Web.Repositories
{
    public class SubcategoriaRepository : ISubcategoriaRepository
    {
        private readonly DbConnection _dbConnection;

        public SubcategoriaRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public List<Subcategoria> ListarTodas()
        {
            var lista = new List<Subcategoria>();

            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand(
                "SP_ListarTodasSubcategorias", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Subcategoria
                {
                    IdSubcategoria = Convert.ToInt32(dr["IdSubcategoria"]),
                    IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                    NombreCategoria = dr["NombreCategoria"].ToString()!,
                    Nombre = dr["Nombre"].ToString()!,
                    Descripcion = dr["Descripcion"] == DBNull.Value
                    ? null
                    : dr["Descripcion"].ToString(),
                    Estado = Convert.ToBoolean(dr["Estado"]),
                    FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                    TotalArticulos = Convert.ToInt32(dr["TotalArticulos"])
                });
            }

            return lista;
        }

        public Subcategoria? ObtenerPorId(int id)
        {
            Subcategoria? subcategoria = null;

            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand(
                "SP_ObtenerSubcategoriaPorId", cn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@IdSubcategoria", SqlDbType.Int).Value = id;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                subcategoria = new Subcategoria
                {
                    IdSubcategoria = Convert.ToInt32(dr["IdSubcategoria"]),
                    IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                    NombreCategoria = dr["NombreCategoria"].ToString()!,
                    Nombre = dr["Nombre"].ToString()!,
                    Descripcion = dr["Descripcion"] == DBNull.Value
                        ? null
                        : dr["Descripcion"].ToString(),
                    Estado = Convert.ToBoolean(dr["Estado"]),
                    FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                };
            }

            return subcategoria;
        }

        public bool Registrar(Subcategoria subcategoria)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand(
                "SP_RegistrarSubcategoria", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdCategoria", SqlDbType.Int)
                .Value = subcategoria.IdCategoria;

            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 200)
                .Value = subcategoria.Nombre;

            cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 500)
                .Value = string.IsNullOrWhiteSpace(subcategoria.Descripcion)
                    ? DBNull.Value
                    : subcategoria.Descripcion;

            cn.Open();

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Actualizar(Subcategoria subcategoria)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand(
                "SP_ActualizarSubcategoria", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdSubcategoria", SqlDbType.Int)
                .Value = subcategoria.IdSubcategoria;

            cmd.Parameters.Add("@IdCategoria", SqlDbType.Int)
                .Value = subcategoria.IdCategoria;

            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 200)
                .Value = subcategoria.Nombre;

            cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 500)
                .Value = string.IsNullOrWhiteSpace(subcategoria.Descripcion)
                    ? DBNull.Value
                    : subcategoria.Descripcion;

            cn.Open();

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool CambiarEstado(int id, bool estado)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand(
                "SP_CambiarEstadoSubcategoria", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdSubcategoria", SqlDbType.Int)
                .Value = id;

            cmd.Parameters.Add("@Estado", SqlDbType.Bit)
                .Value = estado;

            cn.Open();

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
