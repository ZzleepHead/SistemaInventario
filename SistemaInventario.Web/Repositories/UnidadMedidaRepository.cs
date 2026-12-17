using Microsoft.Data.SqlClient;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;
using System.Data;

namespace SistemaInventario.Web.Repositories
{
    public class UnidadMedidaRepository : IUnidadMedidaRepository
    {
        private readonly DbConnection _dbConnection;

        public UnidadMedidaRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public List<UnidadMedida> ListarTodas()
        {
            var lista = new List<UnidadMedida>();

            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_ListarTodasUnidadesMedida", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new UnidadMedida
                {
                    IdUM = Convert.ToInt32(dr["IdUM"]),
                    Nombre = dr["Nombre"].ToString()!,
                    Abreviatura = dr["Abreviatura"].ToString()!,
                    Estado = Convert.ToBoolean(dr["Estado"])
                });
            }

            return lista;
        }

        public UnidadMedida? ObtenerPorId(int id)
        {
            UnidadMedida? unidad = null;

            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_ObtenerUnidadMedidaPorId", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdUM", SqlDbType.Int).Value = id;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                unidad = new UnidadMedida
                {
                    IdUM = Convert.ToInt32(dr["IdUM"]),
                    Nombre = dr["Nombre"].ToString()!,
                    Abreviatura = dr["Abreviatura"].ToString()!,
                    Estado = Convert.ToBoolean(dr["Estado"])
                };
            }

            return unidad;
        }

        public bool Registrar(UnidadMedida unidad)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand("SP_RegistrarUnidadMedida", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value =
                unidad.Nombre.Trim().ToUpper();

            cmd.Parameters.Add("@Abreviatura", SqlDbType.NVarChar, 20).Value =
                unidad.Abreviatura.Trim().ToUpper();

            cn.Open();
            cmd.ExecuteNonQuery();

            return true;
        }

        public bool Actualizar(UnidadMedida unidad)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand("SP_ActualizarUnidadMedida", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdUM", SqlDbType.Int).Value = unidad.IdUM;

            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value =
                unidad.Nombre.Trim().ToUpper();

            cmd.Parameters.Add("@Abreviatura", SqlDbType.NVarChar, 20).Value =
                unidad.Abreviatura.Trim().ToUpper();

            cn.Open();
            cmd.ExecuteNonQuery();

            return true;
        }

        public bool CambiarEstado(int id, bool estado)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();
            using SqlCommand cmd = new SqlCommand("SP_CambiarEstadoUnidadMedida", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdUM", SqlDbType.Int).Value = id;
            cmd.Parameters.Add("@Estado", SqlDbType.Bit).Value = estado;

            cn.Open();
            cmd.ExecuteNonQuery();

            return true;
        }
    }
}