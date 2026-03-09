using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace MSM_EnvasadoAPI.Queries.Produccion
{
    public class Produccion_Queries
    {
        public static readonly string ObtenerProduccionMaquinasTurno = @"
		SELECT  
				ID_MAQUINA
				,CLASE = ParticionesId.CLASE
				,ID_PARTICION
				,ID_PRODUCTO = PR.IdProducto
				,DESCRIPCION_PRODUCTO = PR.Descripcion
				,CONTADOR_PRODUCCION
				,OEE = o.OEE
		FROM (
			SELECT 
				ID_MAQUINA
				,CLASE
				,ID_PARTICION
				,CONTADOR_PRODUCCION = SUM(CONTADOR_PRODUCCION)
			FROM (
				SELECT 
					ID_MAQUINA
					,CLASE = case when h.ID_MAQUINA like '%EQP%' then 'ETIQUETADORA_PALETS' 
						when  h.ID_MAQUINA like '%EMP%' then 'EMPAQUETADORA'
						when h.ID_MAQUINA like '%ENC%' then 'ENCAJONADORA'
						else '' end
					,H.ID_PARTICION
					,CONTADOR_PRODUCCION = ISNULL(CONTADOR_PRODUCCION, 0)
				FROM dbo.COB_MSM_PROD_RESTO_MAQ_HORA h
				--INNER JOIN Equipos M on M.id = H.ID_MAQUINA
				WHERE h.SHC_WORK_SCHED_DAY_PK = @idTurno 
					AND (h.ID_MAQUINA like '%EQP%' OR h.ID_MAQUINA like '%EMP%' OR h.ID_MAQUINA like '%ENC%')
					--AND CLASE IN ('ETIQUETADORA_PALETS', 'EMPAQUETADORA','ENCAJONADORA')
				UNION ALL
				SELECT 
					ID_MAQUINA
					,CLASE = 'LLENADORA'
					,H.ID_PARTICION
					,CONTADOR_PRODUCCION = ISNULL(CONTADOR_PRODUCCION, 0)	
				FROM dbo.COB_MSM_PROD_LLENADORA_HORA H
				WHERE H.SHC_WORK_SCHED_DAY_PK = @idTurno 
			) P GROUP BY ID_MAQUINA, ID_PARTICION, CLASE
		)ParticionesId
		LEFT JOIN Particiones P ON P.Id = ParticionesId.ID_PARTICION
		LEFT JOIN Productos PR ON PR.IdProducto = P.IdProducto
		LEFT JOIN Ordenes O on O.ID = P.IdOrdenPadre
		WHERE CONTADOR_PRODUCCION > 0 OR ID_PARTICION != ''";
    }
}
