
using Microsoft.Data.SqlClient;

namespace SistemaInventario.Web.Data
{
    public class DbConnection
    {
        private readonly IConfiguration _configuration;

        public DbConnection(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public SqlConnection CreateConnection()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")

                ?? throw new InvalidOperationException
                ("No se encontró la cadena de conexión DefaultConnection.");

            return new SqlConnection(connectionString);
        }
    }
}
