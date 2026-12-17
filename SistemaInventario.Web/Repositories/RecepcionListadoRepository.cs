
using Microsoft.Data.SqlClient;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;
using System.Data;

namespace SistemaInventario.Web.Repositories
{
    public class RecepcionListadoRepository : IRecepcionListadoRepository
    {
        private readonly DbConnection _dbConnection;

        public RecepcionListadoRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public List<Recepcion> Listar(
            string? numeroRecepcion,
            string? numeroOrden,
            int? idProveedor,
            string? tipoRecepcion,
            string? estado,
            DateTime? fechaDesde,
            DateTime? fechaHasta)
        {
            var lista = new List<Recepcion>();

            using (var connection = _dbConnection.CreateConnection())
            using (var command = new SqlCommand("SP_ListarRecepciones", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@NumeroRecepcion", SqlDbType.NVarChar, 60).Value =
                    (object?)numeroRecepcion ?? DBNull.Value;

                command.Parameters.Add("@NumeroOrden", SqlDbType.NVarChar, 60).Value =
                    (object?)numeroOrden ?? DBNull.Value;

                command.Parameters.Add("@IdProveedor", SqlDbType.Int).Value =
                    (object?)idProveedor ?? DBNull.Value;

                command.Parameters.Add("@TipoRecepcion", SqlDbType.NVarChar, 30).Value =
                    (object?)tipoRecepcion ?? DBNull.Value;

                command.Parameters.Add("@Estado", SqlDbType.NVarChar, 40).Value =
                    (object?)estado ?? DBNull.Value;

                command.Parameters.Add("@FechaDesde", SqlDbType.Date).Value =
                    (object?)fechaDesde?.Date ?? DBNull.Value;

                command.Parameters.Add("@FechaHasta", SqlDbType.Date).Value =
                    (object?)fechaHasta?.Date ?? DBNull.Value;

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Recepcion
                        {
                            IdRecepcion = Convert.ToInt32(reader["IdRecepcion"]),
                            NumeroRecepcion = reader["NumeroRecepcion"].ToString(),
                            TipoRecepcion = reader["TipoRecepcion"].ToString()!,
                            NumeroEntrega = reader["NumeroEntrega"] == DBNull.Value
                                ? null : reader["NumeroEntrega"].ToString(),
                            RUCProveedor = reader["RUCProveedor"] == DBNull.Value
                                ? null : reader["RUCProveedor"].ToString(),
                            FechaRecepcion = Convert.ToDateTime(reader["FechaRecepcion"]),
                            IdUbicacionRecepcion = Convert.ToInt32(reader["IdUbicacionRecepcion"]),
                            CodigoUbicacion = reader["CodigoUbicacion"].ToString(),
                            Estado = reader["Estado"].ToString()!,
                            IdProveedor = Convert.ToInt32(reader["IdProveedor"]),
                            CodigoProveedor = reader["CodigoProveedor"].ToString(),
                            RazonSocialProveedor = reader["RazonSocial"].ToString(),
                            OrdenesCompra = reader["OrdenesCompra"] == DBNull.Value
                                ? null : reader["OrdenesCompra"].ToString(),
                            TotalDetalles = Convert.ToInt32(reader["TotalDetalles"]),
                            TotalUnidadesRecibidas = Convert.ToInt32(reader["TotalUnidadesRecibidas"])
                        });
                    }
                }
            }

            return lista;
        }
    }
}
