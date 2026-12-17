
using Microsoft.Data.SqlClient;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Repositories
{
    public class UbicacionRepository : IUbicacionRepository
    {
        private readonly DbConnection _dbConnection;

        public UbicacionRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public List<Ubicacion> ListarUbicacionesRecepcion()
        {
            var lista = new List<Ubicacion>();

            using (var connection = _dbConnection.CreateConnection())
            {
                string sql = @"
                    SELECT
                        IdUbicacion,
                        IdPasillo,
                        NumeroUbicacion,
                        Nivel,
                        Estado,
                        TipoUbicacion,
                        CodigoEspecial
                    FROM dbo.Ubicaciones
                    WHERE TipoUbicacion = 'RECEPCION'
                      AND Estado = 1
                    ORDER BY CodigoEspecial;";

                using (var command = new SqlCommand(sql, connection))
                {
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Ubicacion
                            {
                                IdUbicacion = Convert.ToInt32(reader["IdUbicacion"]),

                                IdPasillo = reader["IdPasillo"] == DBNull.Value
                                    ? null
                                    : Convert.ToInt32(reader["IdPasillo"]),

                                NumeroUbicacion = reader["NumeroUbicacion"] == DBNull.Value
                                    ? null
                                    : Convert.ToInt32(reader["NumeroUbicacion"]),

                                Nivel = reader["Nivel"] == DBNull.Value
                                    ? null
                                    : Convert.ToInt32(reader["Nivel"]),

                                Estado = Convert.ToBoolean(reader["Estado"]),

                                TipoUbicacion = reader["TipoUbicacion"].ToString(),

                                CodigoEspecial = reader["CodigoEspecial"].ToString(),

                                CodigoUbicacion = reader["CodigoEspecial"].ToString()
                            });
                        }
                    }
                }
            }

            return lista;
        }
    }
}
