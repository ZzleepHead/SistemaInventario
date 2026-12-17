
using Microsoft.Data.SqlClient;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;
using System.Data;

namespace SistemaInventario.Web.Repositories
{
    public class RecepcionDetalleRepository : IRecepcionDetalleRepository
    {
        private readonly DbConnection _dbConnection;

        public RecepcionDetalleRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public List<RecepcionDetalle> ListarPorRecepcion(int idRecepcion)
        {
            var lista = new List<RecepcionDetalle>();

            using (var connection = _dbConnection.CreateConnection())
            using (var command = new SqlCommand(
                "SP_ListarDetalleRecepcion", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@IdRecepcion", SqlDbType.Int)
                    .Value = idRecepcion;

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new RecepcionDetalle
                        {
                            IdDetalleRecepcion = Convert.ToInt32(reader["IdDetalleRecepcion"]),
                            IdRecepcion = Convert.ToInt32(reader["IdRecepcion"]),
                            IdDetalleOrden = Convert.ToInt32(reader["IdDetalleOrden"]),

                            NumeroOrden = reader["NumeroOrden"].ToString(),

                            IdArticulo = Convert.ToInt32(reader["IdArticulo"]),
                            CodigoArticulo = reader["CodigoArticulo"].ToString(),
                            DescripcionArticulo = reader["DescripcionArticulo"].ToString(),

                            IdUM = Convert.ToInt32(reader["IdUM"]),
                            NombreUM = reader["NombreUM"].ToString(),
                            AbreviaturaUM = reader["AbreviaturaUM"].ToString(),

                            CantidadRecibida = Convert.ToInt32(reader["CantidadRecibida"]),
                            FactorConversionAplicado = Convert.ToInt32(reader["FactorConversionAplicado"]),
                            CantidadEquivalenteBase = Convert.ToInt64(reader["CantidadEquivalenteBase"]),

                            UnidadBase = reader["UnidadBase"].ToString(),

                            IdEstado = Convert.ToInt32(reader["IdEstado"]),
                            CodigoEstado = reader["CodigoEstado"].ToString(),
                            NombreEstado = reader["NombreEstado"].ToString(),

                            IdUbicacion = Convert.ToInt32(reader["IdUbicacion"]),
                            CodigoUbicacion = reader["CodigoUbicacion"].ToString(),

                            Observacion = reader["Observacion"] == DBNull.Value
                                ? null
                                : reader["Observacion"].ToString()
                        });
                    }
                }
            }

            return lista;
        }
    }
}
