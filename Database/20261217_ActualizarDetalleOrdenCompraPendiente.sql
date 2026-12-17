/*
    Actualiza la consulta de detalles de orden para mostrar lo recibido
    acumulado y lo pendiente por recibir en la unidad base del artículo.
*/
USE [BD_SISTEMA_INVENTARIO];
GO
CREATE OR ALTER PROCEDURE [dbo].[SP_ListarDetalleOrdenCompra]
    @IdOrdenCompra INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        D.IdDetalleOrden,
        D.IdOrdenCompra,
        D.IdArticulo,
        A.Codigo AS CodigoArticulo,
        A.Descripcion AS DescripcionArticulo,
        D.IdUM,
        U.Nombre AS NombreUM,
        D.CantidadSolicitada,
        D.FactorConversionSolicitada,
        D.PrecioUnitario,
        D.Observacion,
        CAST(D.CantidadSolicitada * ISNULL(D.PrecioUnitario, 0) AS DECIMAL(18,2)) AS Subtotal,
        UBase.Abreviatura AS AbreviaturaUMBase,
        CAST(ISNULL(Recibido.CantidadRecibidaBase, 0) AS BIGINT) AS CantidadRecibidaBase,
        CAST(CASE
            WHEN (CAST(D.CantidadSolicitada AS BIGINT) * D.FactorConversionSolicitada)
                 - ISNULL(Recibido.CantidadRecibidaBase, 0) < 0 THEN 0
            ELSE (CAST(D.CantidadSolicitada AS BIGINT) * D.FactorConversionSolicitada)
                 - ISNULL(Recibido.CantidadRecibidaBase, 0)
        END AS BIGINT) AS CantidadPendienteBase
    FROM dbo.DetalleOrdenCompra D
    INNER JOIN dbo.Articulos A ON D.IdArticulo = A.IdArticulo
    INNER JOIN dbo.UnidadesMedida U ON D.IdUM = U.IdUM
    INNER JOIN dbo.UnidadesMedida UBase ON A.IdUMBase = UBase.IdUM
    OUTER APPLY (
        SELECT SUM(CAST(DR.CantidadRecibida AS BIGINT) * DR.FactorConversionAplicado) AS CantidadRecibidaBase
        FROM dbo.DetalleRecepcion DR
        INNER JOIN dbo.Recepcion R ON R.IdRecepcion = DR.IdRecepcion
        WHERE DR.IdDetalleOrden = D.IdDetalleOrden
          AND R.Estado <> N'ANULADA'
    ) Recibido
    WHERE D.IdOrdenCompra = @IdOrdenCompra
    ORDER BY D.IdDetalleOrden;
END;
GO
