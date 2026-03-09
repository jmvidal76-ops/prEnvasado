using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Queries.NoConformidad
{
    public class NoConformidad_Queries
    {
		public static readonly string ObtenerNoConformidades = @"
		SELECT [IdNoConformidad]
          ,[IdProduccion]
          ,[SSCC]
          ,[LoteJDE]
          ,[FechaCreacionEtiqueta] AS FechaCreacion
          ,[FechaProduccionEtiqueta] As FechaProduccion
          ,[FechaNoConformidad]
          ,[NumeroLinea]
          ,[Referencia] AS Producto
          ,[IdOrden]
          ,[IdParticion]
          ,[IdTurno]
          ,[Activo]
          ,[Creado]
          ,[CreadoPor]
          ,[Actualizado]
          ,[ActualizadoPor]
		FROM NoConformidadesEnvasado
		WHERE FechaProduccionEtiqueta >= @fechaDesde AND FechaProduccionEtiqueta <= @fechaHasta AND Activo = 1
		ORDER BY FechaProduccionEtiqueta DESC";
	}
}
