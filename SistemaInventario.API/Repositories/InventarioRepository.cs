using System.Data;
using Microsoft.Data.SqlClient;
using SistemaInventario.API.Data;
using SistemaInventario.API.Interfaces;
using SistemaInventario.API.Models;

namespace SistemaInventario.API.Repositories;

public sealed class InventarioRepository : IInventarioRepository
{
    private readonly DbConnection _dbConnection;

    public InventarioRepository(DbConnection dbConnection) => _dbConnection = dbConnection;

    public List<InventarioSaldo> Listar(string? codigo, string? descripcion, int? idUbicacion, int? idEstado)
    {
        var lista = new List<InventarioSaldo>();
        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand("SP_ConsultarInventario", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        connection.Open();
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var saldo = new InventarioSaldo
            {
                IdArticulo = Convert.ToInt32(reader["IdArticulo"]),
                Codigo = reader["Codigo"].ToString()!,
                Descripcion = reader["Descripcion"].ToString()!,
                Categoria = reader["Categoria"].ToString()!,
                Subcategoria = reader["Subcategoria"] == DBNull.Value ? null : reader["Subcategoria"].ToString(),
                CodigoEstado = reader["CodigoEstado"].ToString()!,
                EstadoInventario = reader["EstadoInventario"].ToString()!,
                Ubicacion = reader["Ubicacion"].ToString()!,
                Cantidad = Convert.ToInt32(reader["Cantidad"]),
                UnidadMedida = reader["UnidadMedida"].ToString()!,
                StockMinimo = Convert.ToInt32(reader["StockMinimo"]),
                StockEquivalente = Convert.ToInt64(reader["StockEquivalente"]),
                SituacionStock = reader["SituacionStock"].ToString()!
            };

            if (!string.IsNullOrWhiteSpace(codigo) &&
                !saldo.Codigo.Contains(codigo, StringComparison.OrdinalIgnoreCase)) continue;
            if (!string.IsNullOrWhiteSpace(descripcion) &&
                !saldo.Descripcion.Contains(descripcion, StringComparison.OrdinalIgnoreCase)) continue;
            if (idUbicacion.HasValue && Convert.ToInt32(reader["IdUbicacion"]) != idUbicacion.Value) continue;
            if (idEstado.HasValue && Convert.ToInt32(reader["IdEstado"]) != idEstado.Value) continue;

            lista.Add(saldo);
        }

        return lista;
    }
}
