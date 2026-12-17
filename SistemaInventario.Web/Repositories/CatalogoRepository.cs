using Microsoft.Data.SqlClient;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Repositories
{
    public class CatalogoRepository : ICatalogoRepository
    {
        private readonly DbConnection _dbConnection;

        public CatalogoRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public List<Categoria> ListarCategorias()
        {
            var lista = new List<Categoria>();

            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand("SP_ListarCategorias", cn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Categoria
                {
                    IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                    Nombre = dr["Nombre"].ToString()!
                });
            }

            return lista;
        }


        public List<Subcategoria> ListarSubcategorias(int idCategoria)
        {
            var lista = new List<Subcategoria>();

            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_ListarSubcategorias", cn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdCategoria", System.Data.SqlDbType.Int)
                .Value = idCategoria;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Subcategoria
                {
                    IdSubcategoria = Convert.ToInt32(dr["IdSubcategoria"]),
                    IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                    Nombre = dr["Nombre"].ToString()!,
                    Descripcion = dr["Descripcion"] == DBNull.Value
                        ? null
                        : dr["Descripcion"].ToString(),
                    Estado = Convert.ToBoolean(dr["Estado"])
                });
            }

            return lista;
        }


        public List<UnidadMedida> ListarUnidadesMedida()
        {
            var lista = new List<UnidadMedida>();

            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand("SP_ListarUnidadesMedida", cn);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new UnidadMedida
                {
                    IdUM = Convert.ToInt32(dr["IdUM"]),
                    Nombre = dr["Nombre"].ToString()!,
                    Abreviatura = dr["Abreviatura"].ToString()!
                });
            }

            return lista;
        }
    }
}
