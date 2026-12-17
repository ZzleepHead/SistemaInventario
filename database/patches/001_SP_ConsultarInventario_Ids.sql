/*
    Parche requerido por SistemaInventario.API.
    SP_ConsultarInventario debe exponer IdUbicacion e IdEstado porque
    InventarioRepository utiliza ambos campos para aplicar los filtros.
*/
ALTER PROCEDURE [dbo].[SP_ConsultarInventario]
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH Saldos AS
    (
        SELECT
            i.IdInventario,
            i.IdArticulo,
            i.IdUbicacion,
            i.IdEstado,
            i.IdUM,
            i.Cantidad,
            i.FechaActualizacion,
            CASE
                WHEN i.IdUM = a.IdUMBase THEN CAST(1 AS BIGINT)
                ELSE
                (
                    SELECT TOP 1 c.Factor
                    FROM dbo.ConversionUM c
                    WHERE c.IdArticulo = i.IdArticulo
                      AND c.IdUMOrigen = i.IdUM
                      AND c.IdUMDestino = a.IdUMBase
                      AND c.Estado = 1
                )
            END AS FactorActual
        FROM dbo.Inventario i
        INNER JOIN dbo.Articulos a
            ON a.IdArticulo = i.IdArticulo
    ),
    Totales AS
    (
        SELECT
            IdArticulo,
            SUM(
                CAST(Cantidad AS BIGINT) *
                ISNULL(FactorActual, 0)
            ) AS StockEquivalente
        FROM Saldos
        GROUP BY IdArticulo
    )
    SELECT
        a.IdArticulo,
        a.Codigo,
        a.Descripcion,
        c.Nombre AS Categoria,
        sc.Nombre AS Subcategoria,
        i.IdUbicacion,
        i.IdEstado,
        e.Codigo AS CodigoEstado,
        e.Nombre AS EstadoInventario,
        v.CodigoCompleto AS Ubicacion,
        i.Cantidad,
        um.Abreviatura AS UnidadMedida,
        a.StockMinimo,
        t.StockEquivalente,
        CASE
            WHEN t.StockEquivalente <= a.StockMinimo
                THEN 'STOCK BAJO'
            ELSE 'STOCK NORMAL'
        END AS SituacionStock
    FROM Saldos i
    INNER JOIN dbo.Articulos a
        ON a.IdArticulo = i.IdArticulo
    INNER JOIN dbo.Categorias c
        ON c.IdCategoria = a.IdCategoria
    LEFT JOIN dbo.Subcategorias sc
        ON sc.IdSubcategoria = a.IdSubcategoria
    INNER JOIN dbo.EstadosInventario e
        ON e.IdEstado = i.IdEstado
    INNER JOIN dbo.VistaUbicaciones v
        ON v.IdUbicacion = i.IdUbicacion
    INNER JOIN dbo.UnidadesMedida um
        ON um.IdUM = i.IdUM
    INNER JOIN Totales t
        ON t.IdArticulo = i.IdArticulo
    WHERE i.Cantidad > 0
    ORDER BY
        a.Codigo,
        v.CodigoCompleto,
        e.Codigo,
        um.Abreviatura;
END;
GO
