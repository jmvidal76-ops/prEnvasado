using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace MSM_EnvasadoAPI.Queries.Lotes
{
    public class Lotes_Queries
    {
      //  public static readonly string ObtenerLotesMateriaPrima = @"
      //  SELECT [LOTE_MES] AS IdLoteMes
      //      ,[REFERENCIA_MES] AS IdMaterial
      //      ,[MATERIAL] AS DescripcionMaterial
      //      ,[DESCRIPCION_UBICACION] AS Ubicacion
      //      ,[ID_PROVEEDOR] AS IdProveedor
      //      ,[PROVEEDOR]
      //      ,[LOTE_PROVEEDOR] AS LoteProveedor
      //      ,[CANTIDAD_INICIAL] AS Cantidad
      //      ,[UNIDADES] AS Unidad
      //      ,[FECHA_INICIO_CONSUMO] AS FechaInicioConsumo
      //      ,[FECHA_FIN_CONSUMO] AS FechaFinConsumo
      //  FROM MES_MSM_Trazabilidad.LOT.vLoteConsumido AS LOTES
      //  LEFT JOIN (SELECT
      //  mf.DefID AS IdMaterial
      //  FROM SITMesDb.dbo.MMDefinitions md
      //  INNER JOIN SITMesDb.dbo.MMvBomsWithAlts ba ON md.DefPK = ba.DefPK
      //  INNER JOIN SITMesDb.dbo.MMBomItemAlts bi ON ba.BomAltPK = bi.BomAltPK
      //  INNER JOIN SITMesDb.dbo.MMDefinitions mf ON bi.DefPK = mf.DefPK
      //  WHERE md.DefID = @IdProducto
      //  UNION
      //  SELECT MM.IdMaterial AS IdMaterial
      //  FROM MES_MSM_Trazabilidad.MAT.tMaestroListaMaterialesProductoEnvasadoLocalMES MM
      //  WHERE MM.IdProducto = @IdProducto) AS BOM ON BOM.IdMaterial = LOTES.[REFERENCIA_MES]
      //  WHERE UBICACION_MES LIKE '%'+@idLinea+'%' AND FECHA_FIN_CONSUMO >= @fechaInicio AND FECHA_INICIO_CONSUMO <= @fechaFin
		    //AND (BOM.IdMaterial IS NOT NULL OR LOTES.CLASE_MATERIAL LIKE '%CER%')
      //  ORDER BY FECHA_INICIO_CONSUMO DESC";
    }
}
