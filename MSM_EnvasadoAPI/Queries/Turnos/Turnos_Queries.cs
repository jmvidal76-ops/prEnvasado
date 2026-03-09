using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Queries.Turnos
{
    public class Turnos_Queries
    {
        public static readonly string ObtenerConsolidadoTurnos = @"SELECT [IdConsolidadoTurno]
      ,[SHC_WORK_SCHED_DAY_PK] AS IdTurno
      ,[IdLinea]
      ,[FechaTurno]
      ,[InicioTurno]
      ,[FinTurno]
      ,[IdTipoTurno]
      ,[OEECritico]
      ,[OEEObjetivo]
      ,[IC] * 1000 AS IC
      ,[Rendimiento]
      ,[OEE]
      ,S.Color AS SemaforoColor
      ,[ArranqueWO]
      ,[FinalizacionWO]
      ,[GrupoIC]
      ,[FechaModifRecalculoIC]
      ,[TiempoVaciadoTren]
      ,[Comentario]
      ,[PaletsDespaletizadora]
      ,[EnvasesLlenadora]
      ,[CajasPacksEmpaquetadora]
      ,[PaletsPaletizadora]
      ,[EtiquetadoraPalets]
      ,[RechazosVacios]
      ,[RechazosLlenos]
      ,[Cambios]
      ,[Arranques] 
        FROM ConsolidadoTurnos C 
        LEFT JOIN SemaforoColor S ON S.IdSemaforoColor = C.IdSemaforoColor 
        WHERE IdLinea = @linea AND FechaTurno BETWEEN @fechaInicio AND @fechaFin AND
            (CASE WHEN @turnosNoPlanif = 1 THEN 1 WHEN SHC_WORK_SCHED_DAY_PK > 0 THEN 1 ELSE 0 END = 1)
        ORDER BY FechaTurno DESC, IdTipoTurno DESC";
        
        public static readonly string ActualizarComentarioTurno = @"
            IF @idTurno = 0
            BEGIN
                UPDATE ConsolidadoTurnos SET Comentario = @comentario WHERE IdConsolidadoTurno = @idConsolidadoTurno
            END
            ELSE
            BEGIN
                UPDATE ConsolidadoTurnos SET Comentario = @comentario WHERE SHC_WORK_SCHED_DAY_PK = @idTurno
            END";
        
        public static readonly string ActualizarFechaModifRecalculoICPorIdTurno = @"UPDATE ConsolidadoTurnos SET FechaModifRecalculoIC = @fechaModifRecalculoIC WHERE SHC_WORK_SCHED_DAY_PK = @idTurno";
        
        public static readonly string ActualizarFechaModifRecalculoICPorLineaFechaTipoTurno = @"UPDATE ConsolidadoTurnos 
            SET FechaModifRecalculoIC = @fechaModifRecalculoIC WHERE IdLinea = @linea AND FechaTurno = @fechaTurno AND IdTipoTurno = @idTipoTurno";

        public static readonly string ObtenerDuracionTurno = @"SELECT (DATEDIFF(mi, InicioTurno, FinTurno)/60.0) - COALESCE(DATEDIFF(mi, InicioBreak, FinBreak)/60.0, 0) AS Duracion
            FROM TurnosConBreak WHERE Id = @idTurno";
        
        public static readonly string ObtenerSemaforoTurno = @"SELECT SemaforoColor = s.Color 
            FROM ConsolidadoTurnos t LEFT JOIN SemaforoColor s ON s.idSemaforoColor = t.IdSemaforoColor
            WHERE t.SHC_WORK_SCHED_DAY_PK = @idTurno";

        public static readonly string ObtenerSemaforoArranqueWOTurno = @"SELECT ArranqueWO 
            FROM ConsolidadoTurnos t
            WHERE t.SHC_WORK_SCHED_DAY_PK = @idTurno";

        public static readonly string ObtenerSemaforoFinalizacionWOTurno = @"SELECT FinalizacionWO 
            FROM ConsolidadoTurnos t
            WHERE t.SHC_WORK_SCHED_DAY_PK = @idTurno";

        public static readonly string ObtenerComentarioTurno = @"SELECT Comentario 
            FROM ConsolidadoTurnos
            WHERE SHC_WORK_SCHED_DAY_PK = @idTurno";

        public static readonly string ActualizarOEEObjetivoCriticoPorIdTurno = @"UPDATE ConsolidadoTurnos SET OEEObjetivo = @oeeObjetivo, OEECritico = @oeeCritico WHERE SHC_WORK_SCHED_DAY_PK = @idTurno";

        public static readonly string ObtenerConsolidadoTurnosPorLineaFechaTipoTurno = @"SELECT TOP 1 
               IdConsolidadoTurno
              ,[SHC_WORK_SCHED_DAY_PK] AS IdTurno
              ,[IdLinea]
              ,[FechaTurno]
              ,[InicioTurno]
              ,[FinTurno]
              ,[IdTipoTurno]
              ,[OEECritico]
              ,[OEEObjetivo]
              ,[IC] * 1000 AS IC
              ,[Rendimiento]
              ,[OEE]
              ,S.Color AS SemaforoColor
              ,[ArranqueWO]
              ,[FinalizacionWO]
              ,[GrupoIC]
              ,[FechaModifRecalculoIC]
              ,[TiempoVaciadoTren]
              ,[Comentario]
              ,[PaletsDespaletizadora]
              ,[EnvasesLlenadora]
              ,[CajasPacksEmpaquetadora]
              ,[PaletsPaletizadora]
              ,[EtiquetadoraPalets]
              ,[RechazosVacios]
              ,[RechazosLlenos]
              ,[Cambios]
              ,[Arranques] 
            FROM ConsolidadoTurnos C
            LEFT JOIN SemaforoColor S ON S.IdSemaforoColor = C.IdSemaforoColor 
            WHERE IdLinea = @linea AND FechaTurno = @fechaTurno AND IdTipoTurno = @idTipoTurno";

        public static readonly string CrearConsolidadoTurno = @"INSERT INTO ConsolidadoTurnos
            ([SHC_WORK_SCHED_DAY_PK],[IdLinea],[FechaTurno],[InicioTurno],[FinTurno],[IdTipoTurno],[OEECritico],[OEEObjetivo],[IC],[TiempoVaciadoTren])
            VALUES(@idTurno, @linea, @fechaTurno, @inicioTurno, @finTurno, @idTipoTurno, @oeeCritico, @oeeObjetivo, @ic, @tiempoVaciadoTren)";

        public static readonly string ActualizarIdTurno = @"UPDATE ConsolidadoTurnos SET SHC_WORK_SCHED_DAY_PK = @idTurno WHERE IdConsolidadoTurno = @idConsolidadoTurno";

        public static readonly string ObtenerTurnoOEE = @"SELECT [Id], [InicioTurno], [FinTurno], [InicioBreak], [FinBreak] 
            FROM TurnosOEE WHERE Id = @idTurno";

        public static readonly string ObtenerTurnosBreak = @"
        SELECT Id = T.Id, [Linea], [Fecha], T.InicioTurno, T.FinTurno, [InicioBreak], [FinBreak], IdTipoTurno, NombreTurno = TT.Nombre 
        FROM (
        SELECT T.Id
		        ,T.Linea
		        ,T.Fecha
		        ,T.InicioTurno
		        ,T.FinTurno
		        ,T.InicioBreak
		        ,T.FinBreak
		        ,IdTipoTurno = convert(int, T.IdTipoTurno)
            FROM TurnosConBreak T   
            WHERE T.Id = ISNULL(@idTurno, T.Id) 
            AND Linea = ISNULL(@idLinea, Linea) 
            AND CASE    WHEN @fechaActual is not null 
				            THEN (CASE WHEN @fechaActual >= DATEADD(HH, -8, T.InicioTurno) AND @fechaActual < DATEADD(HH, 8, T.FinTurno) then 1 else 0 end)
                        WHEN @fechaInicio is null then 1
			            WHEN @fechaFin is null then 1
			            WHEN DATEADD(HH, 8, T.InicioTurno) >= @fechaInicio AND DATEADD(HH, -8, T.FinTurno) <= @fechaFin then 1
		            else 0 end = 1
            AND T.IdTipoTurno != 0
	        ) T
        CROSS APPLY dbo.fn_ObtenerFechasTurno8H(T.Id) AS T8
        JOIN tiposTurno TT ON TT.Id = T.IdTipoTurno
        WHERE CASE    WHEN @fechaActual is not null 
				            THEN (CASE WHEN @fechaActual >= T8.FechaInicio8H AND @fechaActual < T8.FechaFin8H then 1 else 0 end)
                        WHEN @fechaInicio is null then 1
			            WHEN @fechaFin is null then 1
			            WHEN T8.FechaInicio8H >= @fechaInicio AND T8.FechaFin8H <= @fechaFin then 1
		            else 0 end = 1
        ORDER BY InicioTurno";

        public static readonly string ObtenerTurnoBreakConsecutivo = @"
        IF @fechaActual is not null
        BEGIN
	        SELECT @idTurno = Id
	        FROM TurnosConBreak
	        WHERE InicioTurno <= @fechaActual AND FinTurno > @fechaActual
                AND Linea = @IdLinea
        END

        IF @idTurno is not null
        BEGIN
	        SELECT @fechaActual = CASE WHEN @anterior = 1 then InicioTurno else FinTurno end
		        , @idLinea = Linea
	        FROM TurnosConBreak
	        WHERE Id = @idTurno
        END

        SELECT TOP(1) Id = T.Id, [Linea], [Fecha], [InicioTurno], [FinTurno], [InicioBreak], [FinBreak], IdTipoTurno = convert(int, T.IdTipoTurno), NombreTurno = TT.Nombre 
        FROM TurnosConBreak T
        JOIN tiposTurno TT ON TT.Id = T.IdTipoTurno
        WHERE 
        Linea = ISNULL(@idLinea, Linea) 
        AND CASE	WHEN @anterior = 1 AND InicioTurno < @fechaActual then 1
			        WHEN @anterior = 0 AND InicioTurno >= @fechaActual then 1
	        else 0 end = 1
        AND TT.Nombre != 'NoWork'
        ORDER BY InicioTurno #ORDER_DIRECTION#";

        public static readonly string ObtenerConsolidadoTurnosPorIdTurno = @"SELECT TOP 1 
               IdConsolidadoTurno
              ,[SHC_WORK_SCHED_DAY_PK] AS IdTurno
              ,[IdLinea]
              ,[FechaTurno]
              ,[InicioTurno]
              ,[FinTurno]
              ,[IdTipoTurno]
              ,[OEECritico]
              ,[OEEObjetivo]
              ,[IC] * 1000 AS IC
              ,[Rendimiento]
              ,[OEE]
              ,S.Color AS SemaforoColor
              ,[ArranqueWO]
              ,[FinalizacionWO]
              ,[GrupoIC]
              ,[FechaModifRecalculoIC]
              ,[TiempoVaciadoTren]
              ,[Comentario]
              ,[PaletsDespaletizadora]
              ,[EnvasesLlenadora]
              ,[CajasPacksEmpaquetadora]
              ,[PaletsPaletizadora]
              ,[EtiquetadoraPalets]
              ,[RechazosVacios]
              ,[RechazosLlenos]
              ,[Cambios]
              ,[Arranques] 
            FROM ConsolidadoTurnos C
            LEFT JOIN SemaforoColor S ON S.IdSemaforoColor = C.IdSemaforoColor 
            WHERE SHC_WORK_SCHED_DAY_PK = @idTurno";


        public static readonly string ObtenerRelevoTurnoOficiales = @"
                SELECT 
                    rto.Id,
                    rto.IdConsolidadoTurno,
                    rto.IdLinea,
                    rto.IdZona,
                    CASE 
                        WHEN ct.SHC_WORK_SCHED_DAY_PK > 0 THEN ct.SHC_WORK_SCHED_DAY_PK
                        ELSE rto.IdTurno
                    END AS IdTurno,
                    ct.IdTipoTurno,
                    rto.Oficial,
                    rto.Notas,
                    ct.FechaTurno,
                    ct.InicioTurno,
                    ct.FinTurno,    
                    rto.FechaAlta,
                    rto.FechaMod
                FROM 
                    MES_MSM.dbo.RelevoTurnoOficialesEnvasado rto
                JOIN 
                    MES_MSM.dbo.ConsolidadoTurnos ct 
                    ON rto.IdConsolidadoTurno = ct.IdConsolidadoTurno
                WHERE 
                    rto.IdConsolidadoTurno = @IdConsolidadoTurno
                    AND rto.IdZona = @IdZona
                ORDER BY 
                    ct.FechaTurno DESC";

        public static readonly string ObtenerRelevosTurnosOficiales = @"
                SELECT 
                    rto.Id,
                    rto.IdConsolidadoTurno,
                    rto.IdLinea,
                    rto.IdZona,
                    CASE 
                        WHEN ct.SHC_WORK_SCHED_DAY_PK > 0 THEN ct.SHC_WORK_SCHED_DAY_PK
                        ELSE rto.IdTurno
                    END AS IdTurno,
                    ct.IdTipoTurno,
                    rto.Oficial,
                    rto.Notas,
                    ct.FechaTurno,
                    ct.InicioTurno,
                    ct.FinTurno,    
                    rto.FechaAlta,
                    rto.FechaMod
                FROM 
                    MES_MSM.dbo.RelevoTurnoOficialesEnvasado rto
                JOIN 
                    MES_MSM.dbo.ConsolidadoTurnos ct 
                    ON rto.IdConsolidadoTurno = ct.IdConsolidadoTurno
                WHERE 
                    -- Si @IdZona está vacío, no filtra, toma todas las zonas
                    (@IdZona = '' OR rto.IdZona = @IdZona)
                    -- Si @IdLinea está vacío, no filtra, toma todas las líneas
                    AND (@IdLinea = '' OR rto.IdLinea = @IdLinea)
                    -- Filtro obligatorio por las fechas
                    AND ct.FechaTurno >= @FechaDesde  
                    AND ct.FechaTurno <= @FechaHasta
                ORDER BY 
                    ct.FechaTurno DESC";

        public static readonly string ActualizarRelevoTurnoOficiales = @"
                UPDATE MES_MSM.dbo.RelevoTurnoOficialesEnvasado
                SET 
                    Notas = ISNULL(@Notas, Notas),
                    Oficial = ISNULL(@Oficial, Oficial)
                WHERE IdConsolidadoTurno = @IdConsolidadoTurno
                AND IdZona = @IdZona;

                -- Capturar filas afectadas antes del trigger
                SET @FilasAfectadas = @@ROWCOUNT;";

        public static readonly string ActivarRelevoTurnoOficiales = @"
                UPDATE MES_MSM.dbo.RelevoTurnoOficialesEnvasado
                SET 
                    IdTurno = 1
                WHERE IdConsolidadoTurno = @IdConsolidadoTurno
                AND IdZona = @IdZona;

                -- Capturar filas afectadas antes del trigger
                SET @FilasAfectadas = @@ROWCOUNT;";

        public static readonly string ObtenerOEETurno = @"SELECT OEE 
            FROM ConsolidadoTurnos
            WHERE SHC_WORK_SCHED_DAY_PK = @idTurno";
    }
}
