namespace MSM_EnvasadoAPI.Queries.Envasado
{
    public class Envasado_Queries
    {
        public static readonly string ObtenerPeticionesMMPPEnvasado = @"
        ;WITH UBI_UNICA AS (
            SELECT *
            FROM (
                SELECT 
                    u.*,
                    ROW_NUMBER() OVER (
                        PARTITION BY u.Nombre 
                        ORDER BY u.Actualizado DESC, u.Creado DESC
                    ) AS rn
                FROM [MES_MSM_Trazabilidad].[UBI].[tUbicacion] u
            ) t
            WHERE rn = 1
        )
        SELECT 
            sm.IdPeticion AS IdSolicitudMision,
            sm.IdTipoSolicitud,
            ts.Nombre AS TipoSolicitudDesc,
            sm.IdEstadoSolicitud,
            es.Nombre AS EstadoSolicitudDesc,
            sm.Fuente,
            sm.Destino,
            sm.Equipo,
            ubi.Descripcion AS NombreEquipo,
            sm.Prioridad,
            sm.IdMaterial,
            m.Descripcion AS DescripcionMaterial,
            sm.LoteProveedor,
            sm.CantidadPeticion AS Cantidad,
            sm.CantidadProcesada,
            sm.EstadoCalidad,
            sm.Notas,            
            COALESCE(smd.Descripcion, sme.Descripcion) AS Error,
            sm.Creado,
            sm.CreadoPor,
            sm.Actualizado,
            sm.ActualizadoPor
        FROM [MES_MSM].[petmmppenv].[Peticiones] sm
        LEFT JOIN [MES_MSM].[dbo].[Materiales] m ON sm.IdMaterial = m.IdMaterial
        LEFT JOIN [MES_MSM].[petmmppenv].[MtrEstados] es ON sm.IdEstadoSolicitud = es.IdEstado
        LEFT JOIN [MES_MSM].[petmmppenv].[TipoSolicitudMPEnvasado] ts ON sm.IdTipoSolicitud = ts.IdTipoSolicitudMPEnvasado
        LEFT JOIN UBI_UNICA ubi ON ubi.Nombre = sm.Equipo

        OUTER APPLY (
            SELECT TOP 1 smd.Descripcion
            FROM [MES_MSM].[petmmppenv].[SolicitudMPEnvasadoMisionDenegada] smd
            WHERE smd.IdSolicitudMision = sm.IdPeticion
            ORDER BY smd.IdSolicitudMPEnvasadoMisionDenegada DESC
        ) smd

        OUTER APPLY (
            SELECT TOP 1 sme.Descripcion
            FROM [MES_MSM].[petmmppenv].[SolicitudMPEnvasadoMisionError] sme
            WHERE sme.IdSolicitudMision = sm.IdPeticion
            ORDER BY sme.IdSolicitudMPEnvasadoMisionError DESC
        ) sme

        WHERE 
            sm.Creado >= @FechaIni
            AND sm.Creado < DATEADD(day, 1, @FechaFin)
            AND (
                COALESCE(@IdLinea, '') = '' 
                OR sm.Destino = @IdLinea 
                OR sm.Fuente = @IdLinea
            );";

        public static readonly string CrearSolicitudEnvasado = @"
        INSERT INTO [MES_MSM].[petmmppenv].[Peticiones] (
            IdTipoSolicitud,
            IdEstadoSolicitud,            
            Fuente,
            Destino,
            Equipo,
            Prioridad,            
            IdMaterial,
            LoteProveedor,
            CantidadPeticion,
            CantidadProcesada,
            EstadoCalidad,
            Notas,
            Creado,
            CreadoPor,
            Actualizado,
            ActualizadoPor
        )
        SELECT TOP 1
            @IdTipoSolicitud,
            @IdEstadoSolicitud,            
            CASE
                WHEN @IdTipoSolicitud = 1 THEN @Linea
                WHEN @IdTipoSolicitud = 2 THEN ISNULL(ubi.IdLinea, @Linea)
                ELSE ubi.IdLinea
            END AS Fuente,
            CASE
                WHEN @IdTipoSolicitud = 1 THEN ubi.IdLinea
                ELSE NULL                                       
            END AS Destino,
            ubi.Nombre AS Equipo,
            @Prioridad,
            m.IdMaterial,
            @LoteProveedor,
            @Cantidad,
            @CantidadRecibida,
            @EstadoCalidad,
            @NotasCambioCalidad,
            @Creado,
            @CreadoPor,
            NULL,  -- Actualizado
            NULL   -- ActualizadoPor
        FROM [MES_MSM].[dbo].[Materiales] AS m
        LEFT JOIN [MES_MSM].[petmmppenv].[MaestroClasesUbicaciones] AS mc
            ON  m.IdClase = mc.IdClaseMMPP
            AND LEFT(LTRIM(REPLACE(m.Descripcion, CHAR(160), '')), 3) = mc.IdSubClaseMMPP
            AND mc.IdLinea = @Linea
        INNER JOIN [MES_MSM_Trazabilidad].[UBI].[tUbicacion] AS ubi
            ON (CASE WHEN @IdTipoSolicitud = 1 THEN mc.IdUbicacionPeticion ELSE mc.IdUbicacionDevolucion END) = ubi.IdUbicacion
        WHERE m.IdMaterial = @IdMaterial
        ORDER BY             
            CASE WHEN mc.IdUbicacionPeticion IS NOT NULL OR mc.IdUbicacionDevolucion IS NOT NULL THEN 0 ELSE 1 END,
            ubi.IdUbicacion;";

        public static readonly string ObtenerStockMMPPEnvasado = @"
        -- Obtiene stock relacionado con los materiales que le pasamos
        WITH SUMA_SOLICITUDES AS (
            SELECT
				sm.Fuente,                
                sm.IdMaterial,			
                sm.EAN,
				sm.Destino,
                COALESCE(SUM(sm.CantidadPeticion), 0) AS TotalUnidadesSolicitadas
            FROM [MES_MSM].[petmmppenv].[Peticiones] sm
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
        LEFT JOIN [MES_MSM].[petmmppenv].[MtrCalculoPalets] mc 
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
        //    public static readonly string ObtenerStockMMPPEnvasado = @"     
        //    -- Obtiene stock relacionado con los materiales que le pasamos
        //    WITH SUMA_SOLICITUDES AS (
        //        SELECT
        //sm.Fuente,                
        //            sm.IdMaterial,			
        //            sm.EAN,
        //sm.Destino,
        //            COALESCE(SUM(sm.Cantidad), 0) AS TotalUnidadesSolicitadas
        //        FROM [MES_MSM].[dbo].[SolicitudMPEnvasadoMision] sm
        //        WHERE sm.IdEstadoSolicitud IN (1, 2, 3) -- Filtramos por los estados válidos
        //        AND sm.IdTipoSolicitud = 1 
        //        GROUP BY sm.Fuente, sm.IdMaterial, sm.EAN, sm.Destino
        //    )
        //    SELECT
        //        m.IdMaterial,
        //        m.Descripcion AS DescripcionMaterial,
        //        m.IdClase AS IdClaseMaterial,
        //        ean.IdProveedor,
        //        ean.Proveedor AS DescripcionProveedor,
        //        s.IdStock,
        //        s.PaletsDisponibles,
        //        s.UnidadesDisponibles,
        //        mc.CalculoPalets,
        //        s.EAN,
        //        s.Lote,
        //        s.Fecha,
        //        s.Creado,
        //        s.CreadoPor,
        //        s.Actualizado,
        //        s.ActualizadoPor,
        //        COALESCE(ss.TotalUnidadesSolicitadas, 0) AS UnidadesSolicitadas
        //    FROM
        //        [MES_MSM].[dbo].[Materiales] m
        //    LEFT JOIN
        //        [MES_MSM].[sml].[Stock] s ON s.IdMaterial = m.IdMaterial
        //    LEFT JOIN [MES_MSM].[sml].[MaestroMMPPCalculoPalets] mc 
        //        ON LTRIM(REPLACE(mc.IdClaseMaterial, CHAR(160), '')) = LTRIM(REPLACE(m.IdClase, CHAR(160), ''))
        //       AND (
        //            LEFT(LTRIM(REPLACE(m.Descripcion, CHAR(160), '')), 3) = LTRIM(REPLACE(mc.IdSubClaseMaterial, CHAR(160), ''))
        //            OR LTRIM(REPLACE(mc.IdSubClaseMaterial, CHAR(160), '')) = ''  -- o subclase vacía
        //           )
        //    OUTER APPLY (
        //        SELECT TOP 1
        //            ean2.IdProveedor,
        //            ean2.Proveedor
        //        FROM
        //            [MES_MSM_Trazabilidad].[MAT].[vMaestroEAN] ean2
        //        WHERE
        //            RIGHT(ean2.EAN, 14) = RIGHT(s.EAN, 14)
        //        ORDER BY ean2.IdMaestroEAN desc
        //    ) ean
        //    LEFT JOIN
        //        SUMA_SOLICITUDES ss ON ss.IdMaterial = m.IdMaterial AND ss.EAN = s.EAN AND ss.Fuente = @Linea
        //    {@Materiales}
        //    {@UnidadesDisp}
        //    ORDER BY m.IdMaterial;";

        public static readonly string ObtenerStockMMPPEnvasadoAgrupado = @"     
        DECLARE @ZonaFiltro VARCHAR(20) = NULLIF(@IdZona, '');

        WITH SUMA_SOLICITUDES AS (
            SELECT Fuente, IdMaterial,
                   SUM(CantidadPeticion) AS TotalUnidadesSolicitadas
            FROM [MES_MSM].[petmmppenv].[Peticiones]
            WHERE IdEstadoSolicitud IN (1,2,3)
              AND IdTipoSolicitud = 1
              AND Fuente = @Linea
            GROUP BY Fuente, IdMaterial
        ),
        CLASES_FILTRADAS AS (
            SELECT DISTINCT 
                LTRIM(RTRIM(IdClaseMMPP)) AS IdClaseMMPP,
                LTRIM(RTRIM(IdSubClaseMMPP)) AS IdSubClaseMMPP
            FROM [MES_MSM].[petmmppenv].vMaestroClaseSubClaseMMPPUbicaciones
            WHERE IdLinea = @Linea
              AND (@ZonaFiltro IS NULL OR IdZona = @ZonaFiltro)
        ),
        BASE AS (
            SELECT
                m.IdMaterial,
                m.Descripcion,
                m.IdClase,
                SUBSTRING(m.Descripcion,1,3) AS IdSubClaseMaterial,
                pr.IdProveedor,
                pr.Nombre as Proveedor,
                s.[SSCC] AS PaletsDisponibles,
                s.[CantidadActual] AS UnidadesDisponibles,
                ss.TotalUnidadesSolicitadas,
                mc.CalculoPalets
            FROM [MES_MSM].[dbo].[Materiales] m
            LEFT JOIN [MES_MSM_Trazabilidad].[LOT].[tLoteMateriaPrima] s ON s.IdMaterial = m.IdMaterial
			LEFT JOIN [MES_MSM_Trazabilidad].[LOT].[tMaestroProveedorLoteMMPP] pr ON pr.IdProveedor = s.IdProveedor
            LEFT JOIN SUMA_SOLICITUDES ss
                   ON ss.IdMaterial = m.IdMaterial
            LEFT JOIN [MES_MSM].[petmmppenv].[MtrCalculoPalets] mc
                   ON mc.IdClaseMaterial = m.IdClase
                  AND (mc.IdSubClaseMaterial = SUBSTRING(m.Descripcion,1,3)
                       OR mc.IdSubClaseMaterial = '')
            INNER JOIN CLASES_FILTRADAS cf
                   ON m.IdClase = cf.IdClaseMMPP
                  AND SUBSTRING(m.Descripcion,1,3) = cf.IdSubClaseMMPP
            WHERE m.IdMaterial IN (@Mat0,@Mat1,@Mat2,@Mat3,@Mat4,@Mat5,@Mat6,@Mat7,@Mat8,@Mat9,@Mat10,@Mat11,@Mat12,@Mat13)
        )
        SELECT
            IdMaterial,
            MAX(Descripcion) AS DescripcionMaterial,
            MAX(IdClase) AS IdClaseMaterial,
            MAX(IdSubClaseMaterial) AS IdSubClaseMaterial,
            MAX(IdProveedor) AS IdProveedor,
            MAX(Proveedor) AS DescripcionProveedor,
            COUNT(PaletsDisponibles) AS PaletsDisponibles,
            SUM(UnidadesDisponibles) AS UnidadesDisponibles,
            MAX(TotalUnidadesSolicitadas) AS UnidadesSolicitadas,
            MAX(CalculoPalets) AS CalculoPalets
        FROM BASE
        GROUP BY IdMaterial
        ORDER BY IdMaterial;";

        public static readonly string ObtenerStockMMPPEnvasadoLote = @"   
        -- Obtiene stock de un material obteniendo los datos con el lote del proveedor (Creacion peticiones Portal, grid abajo con lotes)
        WITH SUMA_SOLICITUDES AS (
            SELECT
                sm.Fuente,
                sm.IdMaterial,
                sm.LoteProveedor,
                SUM(sm.CantidadPeticion) AS TotalUnidadesSolicitadas
            FROM [MES_MSM].[petmmppenv].[Peticiones] sm
            WHERE sm.IdEstadoSolicitud IN (1, 2, 3)
              AND sm.IdTipoSolicitud = 1
            GROUP BY sm.Fuente, sm.IdMaterial, sm.LoteProveedor
        ),
        DATOS AS (
            SELECT
                m.IdMaterial,
                s.LoteProveedor,
                m.Descripcion AS DescripcionMaterial,
                LTRIM(RTRIM(m.IdClase)) AS IdClaseMaterial,
                LTRIM(RTRIM(SUBSTRING(LTRIM(m.Descripcion),1,3))) AS IdSubClaseMaterial,
                pr.IdProveedor,
                pr.Nombre AS DescripcionProveedor,
                MAX(COALESCE(ss.TotalUnidadesSolicitadas, 0)) AS UnidadesSolicitadas,        
                COUNT(*) AS PaletsDisponibles,                   
                SUM(s.CantidadActual) AS UnidadesDisponibles,              
                MIN(s.FechaCaducidad) AS FechaCaducidad,
                MAX(s.FechaEntradaPlanta) AS FechaEntradaPlanta,
                MAX(s.Creado) AS Creado,
                MAX(s.CreadoPor) AS CreadoPor,
                MAX(s.Actualizado) AS Actualizado,
                MAX(s.ActualizadoPor) AS ActualizadoPor

            FROM [MES_MSM].[dbo].[Materiales] m
            LEFT JOIN [MES_MSM_Trazabilidad].[LOT].[tLoteMateriaPrima] s
                   ON s.IdMaterial = m.IdMaterial
            LEFT JOIN [MES_MSM_Trazabilidad].[LOT].[tMaestroProveedorLoteMMPP] pr
                   ON pr.IdProveedor = s.IdProveedor    
            LEFT JOIN SUMA_SOLICITUDES ss
                   ON ss.IdMaterial = m.IdMaterial
                  AND ss.LoteProveedor = s.LoteProveedor
                  AND ss.Fuente = @Linea

            WHERE m.IdMaterial IN (@Mat0)

            GROUP BY
                m.IdMaterial,
                m.Descripcion,
                m.IdClase,
                pr.IdProveedor,
                pr.Nombre,
                s.LoteProveedor
        )

        SELECT *
        FROM DATOS
        ORDER BY
            CASE WHEN FechaCaducidad IS NULL THEN 1 ELSE 0 END,  -- NULLs al final
            FechaCaducidad ASC,
            IdMaterial;";

        public static readonly string ObtenerStockMMPPEnvasadoV2 = @"
        -- Obtiene el stock total de la tabla Stock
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
        LEFT JOIN [MES_MSM].[petmmppenv].[MtrCalculoPalets] mc 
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

        public static readonly string ObtenerDatosMaestroClasesUbicaciones = @"  
        SELECT [IdMaestroClasesUbicaciones]
              ,[IdLinea]
              ,[IdZona]
              ,[IdClaseMMPP]
              ,[IdSubClaseMMPP]
              ,[IdUbicacionPeticion]
              /*,[UbicacionPeticion]
              ,[NombreUbicacionPeticion]
              ,[IdLineaPeticion]
              ,[IdUbicacionCreacionLote]
              ,[UbicacionCreacion]
              ,[NombreUbicacionCreacion]
              ,[IdLineaCreacion]
              ,[IdUbicacionDevolucion]
              ,[UbicacionDevolucion]
              ,[NombreUbicacionDevolucion]
              ,[IdLineaDevolucion]*/
              ,[Creado]
              ,[CreadoPor]
              ,[Actualizado]
              ,[ActualizadoPor]
          FROM [MES_MSM].[petmmppenv].[MaestroClasesUbicaciones] mc 
		  LEFT JOIN [MES_MSM].[dbo].[Materiales] m ON m.IdMaterial = @IdMaterial
		  WHERE mc.IdLinea = @IdLinea
		    AND mc.IdClaseMMPP = LTRIM(REPLACE(m.IdClase, CHAR(160), ''))
            AND mc.IdSubClaseMMPP = LEFT(LTRIM(REPLACE(m.Descripcion, CHAR(160), '')), 3)
        ";
    }
}
