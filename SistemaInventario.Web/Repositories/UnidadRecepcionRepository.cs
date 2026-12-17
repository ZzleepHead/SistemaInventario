
using Microsoft.Data.SqlClient;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;
using System.Data;

namespace SistemaInventario.Web.Repositories
{
    public class UnidadRecepcionRepository : IUnidadRecepcionRepository
    {
        private readonly DbConnection _dbConnection;

        public UnidadRecepcionRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public List<UnidadRecepcion> ListarPorArticulo(int idArticulo)
        {
            var lista = new List<UnidadRecepcion>();

            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_ListarUnidadesRecepcionPorArticulo", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdArticulo", SqlDbType.Int).Value = idArticulo;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new UnidadRecepcion
                {
                    IdUM = Convert.ToInt32(dr["IdUM"]),
                    Nombre = dr["Nombre"].ToString()!,
                    Abreviatura = dr["Abreviatura"].ToString()!,
                    FactorConversion = Convert.ToInt32(dr["FactorConversion"])
                });
            }

            return lista;
        }
    }
}
