using Microsoft.Data.SqlClient;

namespace SistemaInventario.API.Data;

public sealed class DbConnection
{
    private readonly IConfiguration _configuration;

    public DbConnection(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public SqlConnection CreateConnection()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se encontró la cadena DefaultConnection.");
        return new SqlConnection(connectionString);
    }
}
