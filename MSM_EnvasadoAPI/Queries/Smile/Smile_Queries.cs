using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Queries.Smile
{
    public class Smile_Queries
    {
        public static readonly string ObtenerPeticionesMMPPSmile = @"
        SELECT 
            sm.IdSolicitudMision,
            sm.IdTipoSolicitud,
            ts.Nombre AS TipoSolicitudDesc,
            sm.IdEstadoSolicitud,
            es.Nombre AS EstadoSolicitudDesc,
            sm.Fuente,
            sm.Destino,
            sm.Equipo,
            ubi.Descripcion as NombreEquipo,
            sm.Prioridad,
            sm.SSCC,
            sm.IdMaterial,
            m.Descripcion AS DescripcionMaterial,
            sm.EAN,
            sm.Cantidad,
            sm.CantidadRecibida,
            sm.EstadoCalidad,
            sm.NotasCambioCalidad,
            sm.IdEstadoSolicitudPrevio,
            COALESCE(smd.Descripcion, sme.Descripcion) AS Error,
            sm.Creado,
            sm.CreadoPor,
            sm.Actualizado,
            sm.ActualizadoPor
        FROM 
            [MES_MSM].[sml].[SolicitudMision] sm
        LEFT JOIN 
            [MES_MSM].[dbo].[Materiales] m ON sm.IdMaterial = m.IdMaterial
        LEFT JOIN 
            [MES_MSM].[sml].[EstadoSolicitud] es ON sm.IdEstadoSolicitud = es.IdEstadoSolicitud
        LEFT JOIN 
            [MES_MSM].[sml].[TipoSolicitud] ts ON sm.IdTipoSolicitud = ts.IdTipoSolicitud
		LEFT JOIN
			[MES_MSM_Trazabilidad].[UBI].[tUbicacion] ubi ON  ubi.Nombre = sm.Equipo
        OUTER APPLY (
            SELECT TOP 1 smd.Descripcion
            FROM [MES_MSM].[sml].[SolicitudMisionDenegada] smd
            WHERE smd.IdSolicitudMision = sm.IdSolicitudMision
            ORDER BY smd.IdSolicitudMision desc
        ) smd
        OUTER APPLY (
            SELECT TOP 1 sme.Descripcion
            FROM [MES_MSM].[sml].[SolicitudMisionError] sme
            WHERE sme.IdSolicitudMision = sm.IdSolicitudMision
            ORDER BY sme.IdSolicitudMision desc
        ) sme
        WHERE 
            sm.Creado >= @fechaIni AND sm.Creado <= @fechaFin
            AND (@IdLinea = '' OR sm.Destino = @IdLinea OR sm.Fuente = @IdLinea);
        ";

        public static readonly string ObtenerPeticionesMMPPSmilePorParametros = @"
        SELECT 
            sm.IdSolicitudMision,
            sm.IdTipoSolicitud,
            ts.Nombre AS TipoSolicitudDesc,
            sm.IdEstadoSolicitud,
            es.Nombre AS EstadoSolicitudDesc,
            sm.Fuente,
            sm.Destino,
            sm.Equipo,
            ubi.Descripcion as NombreEquipo,
            sm.Prioridad,
            sm.SSCC,
            sm.IdMaterial,
            m.Descripcion AS DescripcionMaterial,
            sm.EAN,
            sm.Cantidad,
            sm.CantidadRecibida,
            sm.EstadoCalidad,
            sm.NotasCambioCalidad,
            sm.IdEstadoSolicitudPrevio,
            COALESCE(smd.Descripcion, sme.Descripcion) AS Error,
            sm.Creado,
            sm.CreadoPor,
            sm.Actualizado,
            sm.ActualizadoPor
        FROM 
            [MES_MSM].[sml].[SolicitudMision] sm
        LEFT JOIN 
            [MES_MSM].[dbo].[Materiales] m ON sm.IdMaterial = m.IdMaterial
        LEFT JOIN 
            [MES_MSM].[sml].[EstadoSolicitud] es ON sm.IdEstadoSolicitud = es.IdEstadoSolicitud
        LEFT JOIN 
            [MES_MSM].[sml].[TipoSolicitud] ts ON sm.IdTipoSolicitud = ts.IdTipoSolicitud
        LEFT JOIN
            [MES_MSM_Trazabilidad].[UBI].[tUbicacion] ubi ON ubi.Nombre = sm.Equipo
        OUTER APPLY (
            SELECT TOP 1 smd.Descripcion
            FROM [MES_MSM].[sml].[SolicitudMisionDenegada] smd
            WHERE smd.IdSolicitudMision = sm.IdSolicitudMision
            ORDER BY smd.IdSolicitudMision desc
        ) smd
        OUTER APPLY (
            SELECT TOP 1 sme.Descripcion
            FROM [MES_MSM].[sml].[SolicitudMisionError] sme
            WHERE sme.IdSolicitudMision = sm.IdSolicitudMision
            ORDER BY sme.IdSolicitudMision desc
        ) sme
        WHERE 
            (@IdSolicitud = 0 OR sm.IdSolicitudMision = @IdSolicitud)
            AND (@SSCC IS NULL OR @SSCC = '' OR sm.SSCC = @SSCC)
            AND (@IdLinea IS NULL OR @IdLinea = '' OR sm.Destino = @IdLinea OR sm.Fuente = @IdLinea)
            AND (@IdMaterial IS NULL OR @IdMaterial = '' OR sm.IdMaterial = @IdMaterial);
        ";

        public static readonly string ObtenerSolicitudCompletadaSmile = @"
        SELECT 
            smc.IdSolicitudMisionCompletada,
            smc.IdSolicitudMision,
            smc.UnidadesRepuestas,
            smc.UnidadesSolicitadas,
            smc.SSCC,
            smc.IdMaterial,
            smc.EAN,
            COALESCE(vme.Proveedor, '') AS Proveedor,
            smc.Lote,
            smc.Cantidad,
            smc.EstadoCalidad,
            smc.FechaProduccion,
            smc.FechaCaducidad,
            smc.Creado,
            smc.CreadoPor,
            smc.Actualizado,
            smc.ActualizadoPor
        FROM 
            [MES_MSM].[sml].[SolicitudMisionCompletada] smc
        LEFT JOIN (
            SELECT 
                EAN,
                Proveedor,
                ROW_NUMBER() OVER (PARTITION BY EAN ORDER BY Fecha DESC) AS rn
            FROM 
                [MES_MSM_Trazabilidad].[MAT].[vMaestroEAN]
        ) vme ON vme.EAN LIKE '%' + smc.EAN + '%' AND vme.rn = 1
        WHERE 
            IdSolicitudMision = @IdSolicitud";

        public static readonly string ActualizarEstadoPeticionSmile = @"        
        UPDATE [MES_MSM].[sml].[SolicitudMision]
           SET 
             IdEstadoSolicitud = @IdEstado,
             Actualizado = GETUTCDATE(),
             ActualizadoPor = @Usuario
         WHERE                
             IdSolicitudMision = @IdSolicitud

        SET @FilasAfectadas = @@ROWCOUNT;";

        public static readonly string ObtenerStockMMPPSmile = @"     
        -- Obtiene stock relacionado con los materiales que le pasamos
        WITH SUMA_SOLICITUDES AS (
            SELECT
				sm.Fuente,                
                sm.IdMaterial,			
                sm.EAN,
				sm.Destino,
                COALESCE(SUM(sm.Cantidad), 0) AS TotalUnidadesSolicitadas
            FROM [MES_MSM].[sml].[SolicitudMision] sm
            WHERE sm.IdEstadoSolicitud IN (1, 2, 3) -- Filtramos por los estados válidos
            AND sm.IdTipoSolicitud = 1 
            GROUP BY sm.Fuente, sm.IdMaterial, sm.EAN, sm.Destino
        )
        SELECT
            m.IdMaterial,
            m.Descripcion AS DescripcionMaterial,
            m.IdClase AS IdClaseMaterial,
            ean.IdProveedor,
            ean.Proveedor AS DescripcionProveedor,
            s.IdStock,
            s.PaletsDisponibles,
            s.UnidadesDisponibles,
            mc.CalculoPalets,
            s.EAN,
            s.Lote,
            s.Fecha,
            s.Creado,
            s.CreadoPor,
            s.Actualizado,
            s.ActualizadoPor,
            COALESCE(ss.TotalUnidadesSolicitadas, 0) AS UnidadesSolicitadas
        FROM
            [MES_MSM].[dbo].[Materiales] m
        LEFT JOIN
            [MES_MSM].[sml].[Stock] s ON s.IdMaterial = m.IdMaterial
        LEFT JOIN [MES_MSM].[sml].[MaestroMMPPCalculoPalets] mc 
            ON LTRIM(REPLACE(mc.IdClaseMaterial, CHAR(160), '')) = LTRIM(REPLACE(m.IdClase, CHAR(160), ''))
           AND (
                LEFT(LTRIM(REPLACE(m.Descripcion, CHAR(160), '')), 3) = LTRIM(REPLACE(mc.IdSubClaseMaterial, CHAR(160), ''))
                OR LTRIM(REPLACE(mc.IdSubClaseMaterial, CHAR(160), '')) = ''  -- o subclase vacía
               )
        OUTER APPLY (
            SELECT TOP 1
                ean2.IdProveedor,
                ean2.Proveedor
            FROM
                [MES_MSM_Trazabilidad].[MAT].[vMaestroEAN] ean2
            WHERE
                RIGHT(ean2.EAN, 14) = RIGHT(s.EAN, 14)
            ORDER BY ean2.IdMaestroEAN desc
        ) ean
        LEFT JOIN
            SUMA_SOLICITUDES ss ON ss.IdMaterial = m.IdMaterial AND ss.EAN = s.EAN AND ss.Fuente = @Linea
        {@Materiales}
        {@UnidadesDisp}
        ORDER BY m.IdMaterial;";

        public static readonly string ObtenerStockMMPPSmileEAN = @"   
        -- Obtiene stock de un material obteniendo los datos con EAN (Creacion peticiones Portal, grid abajo con EAN)

        WITH EAN_CTE AS (
            -- Seleccionamos todos los registros de EAN para cada material sin limitar por el primer proveedor
            SELECT *,
                ROW_NUMBER() OVER (PARTITION BY IdMaterial ORDER BY IdProveedor) AS rn
            FROM [MES_MSM_Trazabilidad].[MAT].[vMaestroEAN]
        ),
        SUMA_SOLICITUDES AS (
            -- Calculamos las solicitudes de unidades
            SELECT
				sm.Fuente,                
                sm.IdMaterial,			
                sm.EAN,
				sm.Destino,
                COALESCE(SUM(sm.Cantidad), 0) AS TotalUnidadesSolicitadas
            FROM [MES_MSM].[sml].[SolicitudMision] sm
            WHERE sm.IdEstadoSolicitud IN (1, 2, 3) -- Filtramos por los estados válidos
            AND sm.IdTipoSolicitud = 1 
            GROUP BY sm.Fuente, sm.IdMaterial, sm.EAN, sm.Destino
        )
        SELECT
            m.IdMaterial,
            ean.EAN,
            m.Descripcion AS DescripcionMaterial,
            RTRIM(LTRIM(m.IdClase)) AS IdClaseMaterial,
			RTRIM(LTRIM(SUBSTRING(LTRIM(m.Descripcion), 1, 3))) AS IdSubClaseMaterial, 
            ean.IdProveedor,
            ean.Proveedor AS DescripcionProveedor,
            COALESCE(SUM(ss.TotalUnidadesSolicitadas), 0) AS UnidadesSolicitadas, -- Total de unidades solicitadas
            SUM(s.PaletsDisponibles) AS PaletsDisponibles, -- Total de palets disponibles
            SUM(s.UnidadesDisponibles) AS UnidadesDisponibles, -- Total de unidades disponibles
            mc.CalculoPalets,
            MAX(s.Lote) AS Lote, -- Tomamos el valor máximo de Lote
            MAX(s.Fecha) AS Fecha, -- Tomamos el valor máximo de Fecha
            MAX(s.Creado) AS Creado, -- Tomamos el valor máximo de Creado
            MAX(s.CreadoPor) AS CreadoPor, -- Tomamos el valor máximo de CreadoPor
            MAX(s.Actualizado) AS Actualizado, -- Tomamos el valor máximo de Actualizado
            MAX(s.ActualizadoPor) AS ActualizadoPor -- Tomamos el valor máximo de ActualizadoPor
        FROM
            [MES_MSM].[dbo].[Materiales] m
        LEFT JOIN
            [MES_MSM].[sml].[Stock] s ON s.IdMaterial = m.IdMaterial
        LEFT JOIN [MES_MSM].[sml].[MaestroMMPPCalculoPalets] mc 
            ON LTRIM(REPLACE(mc.IdClaseMaterial, CHAR(160), '')) = LTRIM(REPLACE(m.IdClase, CHAR(160), ''))
           AND (
                LEFT(LTRIM(REPLACE(m.Descripcion, CHAR(160), '')), 3) = LTRIM(REPLACE(mc.IdSubClaseMaterial, CHAR(160), ''))
                OR LTRIM(REPLACE(mc.IdSubClaseMaterial, CHAR(160), '')) = ''  -- o subclase vacía
               )       
        OUTER APPLY (
            SELECT TOP 1
                ean2.IdProveedor,
                ean2.Proveedor,
                ean2.EAN -- Se agrega EAN a la subconsulta
            FROM
                [MES_MSM_Trazabilidad].[MAT].[vMaestroEAN] ean2
            WHERE
                RIGHT(ean2.EAN, 14) = RIGHT(s.EAN, 14)
            ORDER BY ean2.IdMaestroEAN desc
        ) ean
        LEFT JOIN
            SUMA_SOLICITUDES ss ON ss.IdMaterial = m.IdMaterial AND ss.EAN = s.EAN AND ss.Fuente = @Linea
        {@Materiales}
        {@UnidadesDisp}
        GROUP BY m.IdMaterial, ean.EAN, m.Descripcion, m.IdClase, ean.IdProveedor, ean.Proveedor, mc.CalculoPalets
        ORDER BY m.IdMaterial, ean.EAN; ";


        public static readonly string ObtenerStockMMPPSmileAgrupado = @"     
        -- Agrupado por IdMaterial (Creacion peticiones Portal, stock ventana arriba)(Cracion peticion Terminal stock) SIN EAN
        WITH EAN_CTE AS (
            SELECT *,
                ROW_NUMBER() OVER (PARTITION BY IdMaterial ORDER BY IdProveedor) AS rn
            FROM [MES_MSM_Trazabilidad].[MAT].[vMaestroEAN]
        ),        
        SUMA_SOLICITUDES AS (
            SELECT sm.Fuente,
                   sm.IdMaterial,
                   SUM(sm.Cantidad) AS TotalUnidadesSolicitadas
            FROM [MES_MSM].[sml].[SolicitudMision] sm
            WHERE sm.IdEstadoSolicitud IN (1, 2, 3)
              AND sm.IdTipoSolicitud = 1 
              AND sm.Fuente = @Linea
            GROUP BY sm.Fuente,sm.IdMaterial
        ),
		CLASES_FILTRADAS AS (
			SELECT DISTINCT 
                RTRIM(LTRIM(mcm.IdClaseMMPP))   AS IdClaseMMPP,
                RTRIM(LTRIM(mcm.IdSubClaseMMPP)) AS IdSubClaseMMPP
			FROM [MES_MSM].[sml].vMaestroClaseSubClaseMMPPUbicaciones mcm
			WHERE mcm.IdLinea = @Linea
            AND (mcm.IdZona = @IdZona OR @IdZona = '')
		)
        SELECT
            m.IdMaterial,
            MAX(m.Descripcion) AS DescripcionMaterial,
            MAX(RTRIM(LTRIM(m.IdClase))) AS IdClaseMaterial,
            MAX(RTRIM(LTRIM(SUBSTRING(LTRIM(m.Descripcion), 1, 3)))) AS IdSubClaseMaterial,
            MAX(ean.IdProveedor) AS IdProveedor,
            MAX(ean.Proveedor) AS DescripcionProveedor,
            NULL AS IdStock,
            SUM(s.PaletsDisponibles) AS PaletsDisponibles,
            SUM(s.UnidadesDisponibles) AS UnidadesDisponibles,
            COALESCE(MAX(ss.TotalUnidadesSolicitadas), 0) AS UnidadesSolicitadas,   
            MAX(mc.CalculoPalets) AS CalculoPalets,
            NULL AS EAN,
            NULL AS Lote,
            NULL AS Fecha,
            NULL AS Creado,
            NULL AS CreadoPor,
            NULL AS Actualizado,
            NULL AS ActualizadoPor
        FROM
            [MES_MSM].[dbo].[Materiales] m
        LEFT JOIN
            [MES_MSM].[sml].[Stock] s ON s.IdMaterial = m.IdMaterial
        LEFT JOIN [MES_MSM].[sml].[MaestroMMPPCalculoPalets] mc 
            ON LTRIM(REPLACE(mc.IdClaseMaterial, CHAR(160), '')) = LTRIM(REPLACE(m.IdClase, CHAR(160), ''))
           AND (
                LEFT(LTRIM(REPLACE(m.Descripcion, CHAR(160), '')), 3) = LTRIM(REPLACE(mc.IdSubClaseMaterial, CHAR(160), ''))
                OR LTRIM(REPLACE(mc.IdSubClaseMaterial, CHAR(160), '')) = ''  -- o subclase vacía
               )       
        OUTER APPLY (
            SELECT TOP 1
                ean2.IdProveedor,
                ean2.Proveedor
            FROM
                [MES_MSM_Trazabilidad].[MAT].[vMaestroEAN] ean2
            WHERE
                RIGHT(ean2.EAN, 14) = RIGHT(s.EAN, 14)
            ORDER BY ean2.IdMaestroEAN desc
        ) ean
        LEFT JOIN
            SUMA_SOLICITUDES ss ON ss.IdMaterial = m.IdMaterial AND ss.Fuente = @Linea
		INNER JOIN
            CLASES_FILTRADAS cf ON LTRIM(REPLACE(m.IdClase, CHAR(160), '')) = LTRIM(cf.IdClaseMMPP) AND LEFT(LTRIM(REPLACE(m.Descripcion, CHAR(160), '')), 3) = cf.IdSubClaseMMPP
        {@Materiales}
        {@UnidadesDisp}
        GROUP BY m.IdMaterial
        ORDER BY m.IdMaterial;";

        public static readonly string ObtenerStockMMPPSmileV2 = @"
        -- Obtiene el stock total de la tabla Stock Smile
        SELECT
            s.IdMaterial,
            m.Descripcion AS DescripcionMaterial,
            m.IdClase AS IdClaseMaterial,
            ean.IdProveedor,
            ean.Proveedor AS DescripcionProveedor,
            s.IdStock,
            s.PaletsDisponibles,
            s.UnidadesDisponibles,
            0 AS UnidadesSolicitadas,
            mc.CalculoPalets,
            s.EAN,
            s.Lote,
            s.Fecha,
            s.Creado,
            s.CreadoPor,
            s.Actualizado,
            s.ActualizadoPor
        FROM
            [MES_MSM].[sml].[Stock] s
        LEFT JOIN
            [MES_MSM].[dbo].[Materiales] m ON s.IdMaterial = m.IdMaterial
        LEFT JOIN [MES_MSM].[sml].[MaestroMMPPCalculoPalets] mc 
            ON LTRIM(REPLACE(mc.IdClaseMaterial, CHAR(160), '')) = LTRIM(REPLACE(m.IdClase, CHAR(160), ''))
           AND (
                LEFT(LTRIM(REPLACE(m.Descripcion, CHAR(160), '')), 3) = LTRIM(REPLACE(mc.IdSubClaseMaterial, CHAR(160), ''))
                OR LTRIM(REPLACE(mc.IdSubClaseMaterial, CHAR(160), '')) = ''  -- o subclase vacía
               )       
        OUTER APPLY (
            SELECT TOP 1
                ean2.IdProveedor,
                ean2.Proveedor
            FROM
                [MES_MSM_Trazabilidad].[MAT].[vMaestroEAN] ean2
            WHERE
                RIGHT(ean2.EAN, 14) = RIGHT(s.EAN, 14)
            ORDER BY ean2.IdMaestroEAN desc
        ) ean
        ORDER BY s.IdMaterial;";

        public static readonly string CrearSolicitudSmile = @"        
        INSERT INTO [MES_MSM].[sml].[SolicitudMision] (
            IdTipoSolicitud,
            IdEstadoSolicitud,
            IdEstadoSolicitudPrevio,
            Fuente,
            Destino,
            Equipo,
            Prioridad,
            SSCC,
            IdMaterial,
            EAN,
            Cantidad,
            CantidadRecibida,
            EstadoCalidad,
            NotasCambioCalidad,
            Creado,
            CreadoPor,
            Actualizado,
            ActualizadoPor
        )
        SELECT TOP 1
            @IdTipoSolicitud,
            @IdEstadoSolicitud,
            0,
            CASE
                WHEN @IdTipoSolicitud = 1 THEN @Linea
                WHEN @IdTipoSolicitud = 2 THEN ISNULL(ubi.IdLinea, @Linea)
                ELSE ubi.IdLinea
            END AS Fuente,            
            CASE WHEN @IdTipoSolicitud = 1 THEN ubi.IdLinea ELSE '' END AS Destino,
            ubi.Nombre AS Equipo,
            @Prioridad,
            @SSCC,
            m.IdMaterial,
            @EAN,
            @Cantidad,
            @CantidadRecibida,
            @EstadoCalidad,
            @NotasCambioCalidad,
            @Creado,
            @CreadoPor,
            NULL,
            NULL 
        FROM [MES_MSM].[dbo].[Materiales] m
        LEFT JOIN [MES_MSM].[sml].[vMaestroClaseSubClaseMMPPUbicaciones] mc 
			ON (m.IdClase = mc.IdClaseMMPP AND LEFT(LTRIM(REPLACE(m.Descripcion, CHAR(160), '')), 3) = mc.IdSubClaseMMPP AND mc.IdLinea = @Linea)
        INNER JOIN [MES_MSM_Trazabilidad].[UBI].[tUbicacion] ubi 
            ON  (CASE WHEN @IdTipoSolicitud = 1 THEN mc.IdUbicacionPeticion ELSE mc.IdUbicacionDevolucion END) = ubi.IdUbicacion 
        WHERE m.IdMaterial = @IdMaterial";

        public static readonly string ObtenerDatosMaestroClaseSubClaseMMPPUbicacionLinea = @"  
        SELECT [Id]
              ,[IdLinea]
              ,[IdZona]
              ,[IdClaseMMPP]
              ,[IdSubClaseMMPP]
              ,[IdUbicacionPeticion]
              ,[UbicacionPeticion]
              ,[NombreUbicacionPeticion]
              ,[IdLineaPeticion]
              ,[IdUbicacionCreacionLote]
              ,[UbicacionCreacion]
              ,[NombreUbicacionCreacion]
              ,[IdLineaCreacion]
              ,[IdUbicacionDevolucion]
              ,[UbicacionDevolucion]
              ,[NombreUbicacionDevolucion]
              ,[IdLineaDevolucion]
              ,[Creado]
              ,[CreadoPor]
              ,[Actualizado]
              ,[ActualizadoPor]
          FROM [MES_MSM].[sml].[vMaestroClaseSubClaseMMPPUbicaciones] mc 
          WHERE mc.idLinea = @IdLinea
        ";

        public static readonly string ObtenerDatosMaestroClaseSubClaseMMPPUbicacionMaterial = @"  
        SELECT [Id]
              ,[IdLinea]
              ,[IdZona]
              ,[IdClaseMMPP]
              ,[IdSubClaseMMPP]
              ,[IdUbicacionPeticion]
              ,[UbicacionPeticion]
              ,[NombreUbicacionPeticion]
              ,[IdLineaPeticion]
              ,[IdUbicacionCreacionLote]
              ,[UbicacionCreacion]
              ,[NombreUbicacionCreacion]
              ,[IdLineaCreacion]
              ,[IdUbicacionDevolucion]
              ,[UbicacionDevolucion]
              ,[NombreUbicacionDevolucion]
              ,[IdLineaDevolucion]
              ,[Creado]
              ,[CreadoPor]
              ,[Actualizado]
              ,[ActualizadoPor]
          FROM [MES_MSM].[sml].[vMaestroClaseSubClaseMMPPUbicaciones] mc 
		  LEFT JOIN [MES_MSM].[dbo].[Materiales] m ON m.IdMaterial = @IdMaterial
		  WHERE mc.IdLinea = @IdLinea
		    AND mc.IdClaseMMPP = LTRIM(REPLACE(m.IdClase, CHAR(160), ''))
            AND mc.IdSubClaseMMPP = LEFT(LTRIM(REPLACE(m.Descripcion, CHAR(160), '')), 3)
        ";
    }
}
