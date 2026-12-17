using Microsoft.Data.SqlClient;
using System.Data;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly DbConnection _dbConnection;

        public CategoriaRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public List<Categoria> Listar()
        {
            List<Categoria> lista = new List<Categoria>();

            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand("SP_AdministrarCategorias", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Categoria
                {
                    IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                    Nombre = dr["Nombre"].ToString()!,
                    Descripcion = dr["Descripcion"] == DBNull.Value
                        ? null : dr["Descripcion"].ToString(),
                    Estado = Convert.ToBoolean(dr["Estado"]),
                    FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                    TotalSubcategorias = Convert.ToInt32(dr["TotalSubcategorias"])
                });
            }

            return lista;
        }

        public bool Registrar(Categoria categoria)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand("SP_RegistrarCategoria", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 200).Value =
                categoria.Nombre;

            cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 500).Value =
                (object?)categoria.Descripcion ?? DBNull.Value;

            cn.Open();
            cmd.ExecuteNonQuery();

            return true;
        }

        public bool Actualizar(Categoria categoria)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand("SP_ActualizarCategoria", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value =
                categoria.IdCategoria;

            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 200).Value =
                categoria.Nombre;

            cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 500).Value =
                (object?)categoria.Descripcion ?? DBNull.Value;

            cn.Open();
            cmd.ExecuteNonQuery();

            return true;
        }

        public bool CambiarEstado(int idCategoria, bool estado)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand("SP_CambiarEstadoCategoria", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdCategoria", SqlDbType.Int).Value =
                idCategoria;

            cmd.Parameters.Add("@Estado", SqlDbType.Bit).Value = estado;

            cn.Open();
            cmd.ExecuteNonQuery();

            return true;
        }
    }
}
