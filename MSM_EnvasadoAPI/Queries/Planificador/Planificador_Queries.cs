using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Models.Planificador;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace MSM_EnvasadoAPI.Queries.Planificador
{
    public class Planificador_Queries
    {   
        public static readonly string Obtener_WOPlanificadasJDE =
            @"SELECT      WOJDE.IdWOPlanificadasJDE    
                         ,WOJDE.IdJDE
                         ,WOJDE.IdEstadosWO
                         ,WOJDE.Semana
                         ,WOJDE.FechaSolicitada
                         ,WOJDE.Linea
                         ,WOJDE.IdLinea
                         ,WOJDE.IdProducto
                         ,DescripcionProducto = P.Descripcion
                         ,WOJDE.Cantidad
                         ,WOJDE.UnidadMedida
                         ,WOJDE.Creado
                         ,WOJDE.Actualizado                         
                         ,LineasProducto = (SELECT STUFF((SELECT ',' + convert(nvarchar(50), L2.Id) 
                                           FROM COB_MSM_PARAMETROS_LINEA_PRODUCTO 
                                           JOIN Lineas L2 ON L2.NumeroLinea = FK_LINEAS_ID
                                           WHERE ID_PRODUCTO = WOJDE.IdProducto ORDER BY 1 FOR XML PATH('')),1,1,''))
             FROM [planificador].[WOPlanificadasJDE] WOJDE
             JOIN Productos P ON P.IdProducto = WOJDE.IdProducto
             WHERE WOJDE.ACTIVO = 1 AND IdEstadosWO = 1
             ORDER BY IdLinea, Semana, IdProducto";

        public static readonly string ActualizarEstado_WOPlanificadasJDE =
            @" UPDATE [planificador].[WOPlanificadasJDE] SET
                    IdEstadosWO = @nuevoEstado
                    ,Actualizado = GETUTCDATE()
                    ,ActualizadoPor = '#USER_UPDATE#'
            WHERE IdWOPlanificadasJDE in (#IDS#) 
                   OR IdJDE in (#IDS_JDE#)";

        // Esta query inserta en las WOSecuenciadasMES las posibles WO Manuales que se hayan creado
        public static readonly string Procesar_WOsManuales =
            @"
            --Creación de WOS Manuales
            MERGE planificador.WOSecuenciadasMES T
            using (
	            SELECT * 
	            FROM Ordenes 
	            WHERE EstadoAct in ('Planificada', 'Creada')
	            AND SUBSTRING(Id, 1, 2) like 'OM'
                AND FecIniEstimada >= @fechaInicio AND FecFinEstimada <= @fechaFin
            ) S
            ON T.IdMES like S.Id
            WHEN NOT MATCHED THEN
            INSERT (IdMES, Cantidad, CantidadOriginal, UOM, IdLinea, FechaInicioPlanificada, FechaFinPlanificada, FechaEntrega, IdProducto, 
	            Descripcion, VelocidadNominal, CodigoOriginal, OEEPlanificacion, CreadoPor)
            VALUES(S.Id, S.CantidadPlanificada, S.CantidadPlanificada, S.UOM, S.Linea, S.FecIniEstimada, S.FecFinEstimada, S.FecFinEstimada, S.IdProducto,
	            ISNULL(S.Descripcion, ''), S.VelocidadNominal, S.CodigoJDE, S.OEEPreactor, 'MES_Planificador');
            ";

        // Esta query actualiza los estados de las WOs Secuenciadas para que cuadren con los estados de las WOs reales.
        // En el caso de que se detecte un cambio de estado en las Secuenciadas, se asignan los datos de la WO Final de Ordenes (puede haber discrepancias si se
        // edita una WO que en ese momento ha cambiado de estado en MES pero no se ha recargado el planificador y no se refleja)
        public static readonly string Procesar_WOSecuenciadasMES =
            @"    
            DECLARE @EstadosIniciales Table (IdMES nvarchar(30), EstadoInicial int)
            DECLARE @EstadosModificados Table (IdMES nvarchar(30))

            INSERT INTO @EstadosIniciales 
            SELECT IdMES, IdEstadosWO 
            FROM planificador.WOSecuenciadasMES
            WHERE IdMES IS NOT NULL
            AND FechaInicioPlanificada >= @fechaInicio 
            AND FechaInicioPlanificada <= @fechaFin 

            -- Actualización de Estados de WO, si una WO cancelada en el planificador no lo está en MES, se restaura en el planificador
            MERGE planificador.WOSecuenciadasMES T
            using (
	            SELECT *
	            FROM Ordenes
	            WHERE FecIniEstimada >= @fechaInicio AND FecFinEstimada <= @fechaFin
            ) S
            ON T.IdMES like S.Id AND ISNULL(T.Exportado, DATEADD(day, -1, S.FecHorAct)) < S.FecHorAct
            WHEN MATCHED THEN 
	            UPDATE SET T.IdEstadosWO = case when S.EstadoAct in ('Preparación', 'Iniciando', 'Pausada', 'Producción', 'Finalizando') then 3
									            when S.EstadoAct in ('Finalizada', 'Cerrada') then 4
									            when S.EstadoAct in ('Cancelada') then 5 
									            when S.EstadoAct in ('Planificada', 'Creada') then 2 
									            else T.IdEstadosWO end
                           ,T.Activo = case when S.EstadoAct not in ('Cancelada', 'Finalizada', 'Cerrada') then 1 else T.Activo end
                           ,T.Exportado = case when T.Exportado IS NULL OR (S.EstadoAct in ('Planificada', 'Creada') AND T.IdEstadosWO != 2) then GETUTCDATE() else T.Exportado end
            ;

            -- Las WOs del secuenciador que hayan cambiado de estado en el paso anterior se setean con sus valores de Ordenes
            UPDATE SM SET
	            SM.FechaInicioPlanificada = O.FecIniEstimada,
	            SM.FechaFinPlanificada = O.FecFinEstimada,
	            SM.Cantidad = O.CantidadPlanificada
            OUTPUT INSERTED.IdMES INTO @EstadosModificados 
            FROM planificador.WOSecuenciadasMES SM
            JOIN Ordenes O ON O.Id = SM.IdMES
            JOIN @EstadosIniciales EI ON SM.IdMES = EI.IdMES
            WHERE EI.EstadoInicial != SM.IdEstadosWO

            SELECT * FROM @EstadosModificados

            -- Si existe alguna WO en el planificador que no exista en MES se borra del planificador
            DELETE FROM planificador.WOSecuenciadasMES
            WHERE IdMES is not NULL AND NOT EXISTS (SELECT 1 FROM ordenes O where O.Id = IdMES)
            ;";

        public static readonly string Obtener_WOSecuenciadasMES =
            @"SELECT	IdWOSecuenciadasMES					= IdWOSecuenciadasMES
		            ,IdEstadosWO						= IdEstadosWO
		            ,IdMES								= IdMes
		            ,Cantidad							= Cantidad
		            ,CantidadOriginal					= CantidadOriginal
		            ,UOM								= UOM
		            ,IdLinea							= IdLinea
		            ,LineasProducto						= (SELECT STUFF((SELECT ',' + convert(nvarchar(50), L2.Id) 
           									               FROM COB_MSM_PARAMETROS_LINEA_PRODUCTO 
           									               JOIN Lineas L2 ON L2.NumeroLinea = FK_LINEAS_ID
           									               WHERE ID_PRODUCTO = O.IdProducto  ORDER BY 1 FOR XML PATH('')),1,1,'')) 
		            ,FechaInicioPlanificada				= FechaInicioPlanificada
		            ,FechaFinPlanificada				= FechaFinPlanificada
                    ,FechaEntrega                       = FechaEntrega
		            ,IdProducto							= O.IdProducto
		            ,DescripcionProducto				= P.Descripcion
		            ,Descripcion						= O.Descripcion
		            ,VelocidadNominal					= O.VelocidadNominal
		            ,CodigoOriginal						= O.CodigoOriginal
		            ,OEEPlanificacion					= O.OEEPlanificacion
                    ,AutoAjuste                         = O.Autoajuste
                    ,TipoPreparacion                    = O.TipoPreparacion
                    ,TiempoPreparacion                  = O.TiempoPreparacion
            FROM planificador.WOSecuenciadasMES O
            JOIN Productos P ON O.IdProducto = P.IdProducto
            WHERE O.Activo = 1
	            AND IdLinea = ISNULL(@idLinea, IdLinea)
                AND FechaInicioPlanificada >= @fechaInicio AND FechaFinPlanificada <= @fechaFin
            ";

        public static readonly string Exportar_Planificacion =
            @"SELECT IdWOSecuenciadasMES
		            ,IdMES
		            ,Cantidad
		            ,UOM
		            ,A.IdLinea
		            ,FechaInicioPlanificada
		            ,FechaFinPlanificada
		            ,FechaEntrega
		            ,IdProducto
		            ,A.Descripcion
		            ,CodigoOriginal
		            ,Estado = 'Planificada' 
		            ,Accion = 0
            FROM  planificador.WOSecuenciadasMES A
            LEFT JOIN lineas L ON A.IdLinea = L.id
            WHERE Activo = 1
	            AND IdEstadosWO = 2
	            AND IdMES is NULL
	            AND FechaInicioPlanificada >= @fechaInicio 
	            AND FechaInicioPlanificada <= @fechaFin 
                #FILTRO_LINEAS#
            UNION
            SELECT IdWOSecuenciadasMES
		            ,IdMES
		            ,Cantidad
		            ,UOM
		            ,A.IdLinea
		            ,FechaInicioPlanificada
		            ,FechaFinPlanificada
		            ,FechaEntrega
		            ,IdProducto
		            ,A.Descripcion
		            ,CodigoOriginal
		            ,Estado = 'Planificada'
		            ,Accion = 1
            FROM  planificador.WOSecuenciadasMES A
            LEFT JOIN lineas L ON A.IdLinea = L.id
            WHERE Activo = 1
	            AND IdEstadosWO = 2
	            AND IdMES is not NULL
	            AND (Exportado is null OR Exportado < ISNULL(Actualizado, Creado))
	            AND FechaInicioPlanificada >= @fechaInicio 
	            AND FechaInicioPlanificada <= @fechaFin 
                #FILTRO_LINEAS#
            UNION
            SELECT IdWOSecuenciadasMES
		            ,IdMES
		            ,Cantidad
		            ,UOM
		            ,A1.IdLinea
		            ,FechaInicioPlanificada
		            ,FechaFinPlanificada
		            ,FechaEntrega
		            ,IdProducto
		            ,A1.Descripcion
		            ,CodigoOriginal
		            ,Estado = 'Cancelada'
		            ,Accion = 2
            FROM planificador.WOSecuenciadasMES A1
            LEFT JOIN lineas L ON A1.IdLinea = L.id
            WHERE Activo = 0
	            AND IdEstadosWO = 2
	            AND IdMES is not NULL
	            AND (Exportado is null OR Exportado < ISNULL(Actualizado, Creado))
	            AND FechaInicioPlanificada >= @fechaInicio 
	            AND FechaInicioPlanificada <= @fechaFin 
                #FILTRO_LINEAS#
	            AND NOT EXISTS (SELECT 1 FROM planificador.WOSecuenciadasMES A2 where A2.IdMES = A1.IdMES AND A2.Activo = 1)";

        public static readonly string Crear_WOSecuenciadasMES =
        @"INSERT INTO [planificador].[WOSecuenciadasMES]
                           ([Cantidad]
                           ,[CantidadOriginal]
                           ,[UOM]
                           ,[IdLinea]
                           ,[FechaInicioPlanificada]
                           ,[FechaFinPlanificada]
                           ,[FechaEntrega]
                           ,[IdProducto]
                           ,[Descripcion]
                           ,[VelocidadNominal]
                           ,[CodigoOriginal]
                           ,[OEEPlanificacion]
                           ,AutoAjuste
                           ,TipoPreparacion
                           ,TiempoPreparacion    
                           ,[CreadoPor])
                    VALUES
                          ";

        public static string Post_Secuenciadas(WOSecuenciadasMES_DTO dto)
        {
           var res = @" ("  + dto.Cantidad.ToString().Replace(',', '.') + "\n"
                        + ", "  + dto.CantidadOriginal.ToString().Replace(',', '.') + "\n"
                        + ", '" + dto.UOM + "'\n"                      
                        + ", '" + dto.IdLinea + "'\n"
                        + ", '" + dto.FechaInicioPlanificada.ToString("yyyy-MM-dd HH:mm:ss:fff") + "'\n"
                        + ", '" + dto.FechaFinPlanificada.ToString("yyyy-MM-dd HH:mm:ss:fff") + "'\n"
                        + ", '" + dto.FechaEntrega.ToString("yyyy-MM-dd HH:mm:ss:fff") + "'\n"
                        + ", '" + dto.IdProducto + "'\n"
                        + ", '" + dto.Descripcion.Replace("'", "''") + "'\n"
                        + ", "  + dto.VelocidadNominal.ToString().Replace(',', '.') + "\n"
                        + ", '" + dto.CodigoOriginal + "'\n"
                        + ", "  + dto.OEEPlanificacion.ToString().Replace(',', '.') + "\n"
                        + ", "  + (dto.AutoAjuste ? 1 : 0) + "\n"
                        + ", '" + dto.TipoPreparacion + "'\n"
                        + ", "  + dto.TiempoPreparacion + "\n"
                        + ", '" + dto.CreadoPor + "'\n"
                        + "),";
            return res;
        }

        public static string Put_Secuenciadas(WOSecuenciadasMES_DTO dto)
        {
            var res = @"UPDATE [planificador].[WOSecuenciadasMES]
                          SET "  
                         + " [Cantidad]                          = " + dto.Cantidad.ToString().Replace(',','.') + "\n"
                         + " ,[FechaInicioPlanificada]           = '" + dto.FechaInicioPlanificada.ToString("yyyy-MM-dd HH:mm:ss:fff") + "'\n"
                         + " ,[FechaFinPlanificada]              = '" + dto.FechaFinPlanificada.ToString("yyyy-MM-dd HH:mm:ss:fff") + "'\n"
                         + " ,[Descripcion]                      = '" + dto.Descripcion.Replace("'", "''") + "'\n"
                         + " ,[VelocidadNominal]                 = " + dto.VelocidadNominal + "\n"
                         + " ,[IdLinea]                          = '" + dto.IdLinea + "'\n"
                         + " ,[OEEPlanificacion]                 = " + dto.OEEPlanificacion.ToString().Replace(',', '.') + "\n"
                         + " ,[AutoAjuste       ]                = " + (dto.AutoAjuste ? 1 : 0) + "\n"
                         + " ,[TipoPreparacion]                  = '" + dto.TipoPreparacion + "'\n"
                         + " ,[TiempoPreparacion]                = " + dto.TiempoPreparacion + "\n"
                         + " ,[Actualizado]                      = GETUTCDATE()"
                         + " ,[ActualizadoPor]                   = '" + dto.ActualizadoPor + "'\n"
                         + "WHERE IdWOSecuenciadasMES = " + dto.IdWOSecuenciadasMES + "\n"
                         + @" AND Activo = 1" + "\n";

            return res;
        }

        public static readonly string Borrar_WOSecuenciadasMES =
                         @"UPDATE [planificador].[WOSecuenciadasMES]
                           SET   [Activo]                        = " + 0 + "\n"
                            + " ,[Actualizado]                   = GETUTCDATE()"
                            + " ,[ActualizadoPor]               = '#USER_UPDATE#'" + "\n"
                            + "WHERE IdWOSecuenciadasMES in (#IDS#)";

        public static readonly string ActualizarIdMES_WOSecuenciadas =
            @"UPDATE [planificador].[WOSecuenciadasMES] SET
                IdMES = '#IDMES#',
                Actualizado = GETUTCDATE(),
                ActualizadoPor = '#USER_UPDATE#'
              WHERE IdWOSecuenciadasMES = #ID#
                AND Activo = 1
            ";

        public static readonly string ActualizarFechaExportacion_WOSecuenciadas =
            @"UPDATE [planificador].[WOSecuenciadasMES] SET
                Exportado = GETUTCDATE()
              WHERE IdWOSecuenciadasMES in (#IDS#)               
            ";

        public static readonly string ObtenerConfiguracion =
            @"SELECT    IdConfiguraciones
                        ,Clave
                        ,Valor
                        ,Orden
                        ,Tipo
            FROM [planificador].[Configuraciones] 
            WHERE ACTIVO = 1
            ORDER BY ORDEN";

        public static readonly string ObtenerConfiguracionPorId =
            @"SELECT    IdConfiguraciones
                        ,Clave
                        ,Valor
                        ,Orden
                        ,Tipo
            FROM [planificador].[Configuraciones] 
            WHERE IdConfiguraciones = @ID AND
            ACTIVO = 1";

        public static readonly string ActualizarConfiguracion =
            @"UPDATE planificador.Configuraciones SET
                Valor = @VALOR
            WHERE IdConfiguraciones = @ID 
            AND ACTIVO = 1";

        public static readonly string UltimasProduccionesLineas =
            @"SELECT IdLinea = A.Linea
		            ,FechaInicio = A.FechaIni
		            ,A.FechaFin
		            ,A.IdProducto
            FROM (
	            SELECT Linea
			            ,FechaIni = FecIniEstimada
			            ,FechaFin = FecFinEstimada
			            ,IdProducto
			            ,rn = ROW_NUMBER() OVER (PARTITION BY Linea ORDER BY FecFinEstimada DESC)
	            FROM Ordenes O
	            WHERE EstadoAct not like 'cancelada'
		            AND (FecIniEstimada < @FECHA)
            ) A
            WHERE A.rn = 1";

        public static readonly string ProductosSIGI =
            @"
            SELECT ID_PRODUCTO = convert(int, p.CODPALET), P.DESCRIPCION, P.FIRMA
            FROM [SIGI].[SIGI].[dbo].[PRODUCTOS] P
            JOIN MES_MSM.dbo.Productos Pr ON Pr.IdProducto = P.CODPALET COLLATE Modern_Spanish_CI_AS
            ";


        //public static readonly string InformePlanificacionExcel =
        //    @"SELECT Id
        //      ,FechaInicioPlanificada = FecIniEstimada
        //      ,FechaFinPlanificada = FecFinEstimada
        //      ,IdLinea = Linea
        //      ,WO.IdProducto
        //      ,DescripcionProducto = P.Descripcion
        //      ,P.Marca
        //      ,Cantidad = CantidadPlanificada
        //            ,UOM
        //      ,EnvasesPorPalet
        //      ,CajasPorPalet
        //      ,HectolitrosProducto = Convert(float, HectolitrosProducto)
        //      ,VelocidadNominal
        //      ,OEE = OEEPreactor
        //            ,WO.Descripcion
        //    FROM Ordenes WO
        //    join Productos P ON p.IdProducto = WO.IdProducto
        //    WHERE (DatePart(year, FecIniEstimada) = DatePart(year, GETDATE()) OR DatePart(year, FecFinEstimada) = DatePart(year, GETDATE())) 
        //     AND (DatePart(iso_week, FecIniEstimada) = @semana /*OR DatePart(iso_week, FecFinEstimada) = @semana*/) 
        //        AND WO.EstadoAct NOT IN ('Cancelada', 'Creada')

        //    SELECT T.Id
        //      , [Linea]
        //      , [Fecha]
        //      , [InicioTurno]
        //      , [FinTurno]
        //      , [InicioBreak]
        //      , [FinBreak]
        //      , IdTipoTurno = convert(int, T.IdTipoTurno)
        //      , NombreTurno = TT.Nombre 
        //    FROM TurnosConBreak T
        //    JOIN tiposTurno TT ON TT.Id = T.IdTipoTurno
        //    WHERE (DatePart(year, InicioTurno) = DatePart(year, GETDATE()) OR DatePart(year, FinTurno) = DatePart(year, GETDATE())) 
        //     AND (DatePart(iso_week, InicioTurno) = @semana /*OR DatePart(iso_week, FinTurno) = @semana*/) 
        //     AND TT.Nombre != 'NoWork'
        //    ORDER BY InicioTurno";

        #region JustificacionesExportacion

        public static readonly string JustificacionesExportacion_GET =
            @"
            SET DATEFIRST 1;
            SELECT IdJustificacion
                  ,Anio
                  ,Semana
	              ,W1.Week1Monday
	              ,W.WeekStart
                  ,Linea
                  ,JE.IdMotivo
	              ,M.Motivo
	              ,M.Descripcion AS DescripcionMotivo
                  ,Comentario
                  ,FechaCreado
                  ,Creado
                  ,FechaActualizado
                  ,Actualizado
              FROM [MES_MSM].[planificador].[JustificacionesExportacion] JE
              INNER JOIN MES_MSM.dbo.AdherenciaMotivos M ON M.IdMotivo = JE.IdMotivo
              CROSS APPLY (
	              SELECT
		              -- Lunes de la semana ISO 1 del año: la semana que contiene el 4 de enero
		              Week1Monday = DATEADD(day,
								            1 - DATEPART(weekday, DATEFROMPARTS(JE.Anio, 1, 4)),
								            DATEFROMPARTS(JE.Anio, 1, 4))
              ) W1
              CROSS APPLY (
                SELECT
                  WeekStart = DATEADD(day, (JE.Semana - 1) * 7, w1.Week1Monday)
            ) W
            WHERE   w.WeekStart >= ISNULL(@fechaDesde, W.WeekStart)
              AND   w.WeekStart <  ISNULL(@fechaHasta, DATEADD(day, 1, W.WeekStart))   -- excluye el último lunes
            ORDER BY Anio, Semana, Linea;
            ";

        public static readonly string JustificacionesExportacion_CREATE =
            @"
            INSERT INTO [MES_MSM].[planificador].[JustificacionesExportacion] (Anio, Semana, Linea, IdMotivo, Comentario, Creado)
            VALUES(@Anio, @Semana, @Linea, @IdMotivo, @Comentario, @Creado)
            ";

        public static readonly string JustificacionesExportacion_UPDATE =
            @"
            UPDATE [MES_MSM].[planificador].[JustificacionesExportacion] SET
                Anio = @Anio,
                Semana = @Semana,
                Linea = @Linea,
                IdMotivo = @IdMotivo,
                Comentario = @Comentario,
                Actualizado = @Actualizado,
                FechaActualizado = GETUTCDATE()
            WHERE IdJustificacion = @IdJustificacion
            ";

        public static readonly string JustificacionesExportacion_DELETE =
            @"
            DELETE FROM [MES_MSM].[planificador].[JustificacionesExportacion]
            WHERE IdJustificacion = @IdJustificacion
            ";

        #endregion
    }
}
