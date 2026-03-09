using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace MSM_EnvasadoAPI.Queries.AccionCorrectivaTurno
{
    public class AccionCorrectivaTurno_Queries
    {
        public static readonly string ObtenerAccionesCorrectivasTurno = @"	
			SELECT ac.AccionCorrectivaID,
					ac.TurnoID,
					ac.MaquinaID,
					MaquinaNombre = m.Descripcion,
					ac.ParoID,
					ac.ComentarioParo,
					Duracion = Convert(decimal, ac.Duracion),
					PerdidaRendimiento = Convert(decimal, ac.PerdidaRendimiento),
					ac.Responsable,
					ac.AccionRealizada,
					ac.Estado,
					ac.Observaciones,
					ac.CreadaManual,
					ac.OT
			FROM AccionCorrectivaTurnoEnvasado ac
			LEFT JOIN (SELECT DISTINCT m.CodigoMaquina, m.Descripcion FROM MaquinasEnvasado m) m on m.CodigoMaquina = ac.MaquinaID
			WHERE TurnoID = @IdTurno
			ORDER BY CreadaManual, MaquinaNombre, ParoID DESC
			";

		public static readonly string EditarAccionCorrectivaTurno = @"
			UPDATE AccionCorrectivaTurnoEnvasado SET
				Responsable = @Responsable,
				AccionRealizada = @AccionRealizada,
				Estado = @Estado,
				Observaciones = @Observaciones,
				MaquinaId = CASE WHEN ParoID is null then @MaquinaId else MaquinaId end,
				Actualizado = GETUTCDATE(),
				ActualizadoPor = @ActualizadoPor
			WHERE AccionCorrectivaID = @IdAccionCorrectiva";

		public static readonly string PatchAccionCorrectivaTurno = @"
			UPDATE AccionCorrectivaTurnoEnvasado SET
				Actualizado = GETUTCDATE(),
				#PARAMS#
			WHERE AccionCorrectivaID = @IdAccionCorrectiva";

		public static readonly string EditarAccionCorrectivaTurnoPorParo = @"
			DECLARE @DuracionTurno FLOAT
			DECLARE @IdTurno int

			SELECT @IdTurno = Turno FROM ParosPerdidas Where Id = @IdParo
			SELECT @DuracionTurno = CASE WHEN InicioBreak IS NULL THEN DATEDIFF(s, InicioTurno, FinTurno)
					ELSE DATEDIFF(s, InicioTurno, InicioBreak) + DATEDIFF(s, FinBreak, FinTurno) end
			FROM TurnosConBreak WHERE Id = @IdTurno

			if (SELECT IdTipoParoPerdida From ParosPerdidas Where Id = @IdParo) = 1
			begin
				-- Paro Mayor
				UPDATE B SET
					ComentarioParo = p.Observaciones,
					Duracion = p.Duracion,
					PerdidaRendimiento = p.Duracion * 100 / @DuracionTurno,
					Actualizado = GETUTCDATE(),
					ActualizadoPor = @ActualizadoPor
				FROM AccionCorrectivaTurnoEnvasado B
				Join ParosPerdidas p on p.Id = B.ParoID AND B.ParoID = @IdParo
				WHERE ParoID = @IdParo

			end else begin
				-- Paros Menores
	
				UPDATE B SET
					Duracion = p.Duracion,
					PerdidaRendimiento = p.Duracion * 100 / @DuracionTurno,
					Actualizado = GETUTCDATE(),
					ActualizadoPor = @ActualizadoPor
				FROM AccionCorrectivaTurnoEnvasado B
				JOIN 
				(SELECT 
					MaquinaCausaId,
					Duracion = SUM(Duracion)
				FROM ParosPerdidas p
				WHERE IdTipoParoPerdida = 2 
				AND Turno = @IdTurno 
				AND ISNULL(MaquinaCausaId, '') = (SELECT ISNULL(MaquinaCausaId, '') FROM ParosPerdidas WHERE Id = @IdParo)
				GROUP BY MaquinaCausaId) p on p.MaquinaCausaId = B.MaquinaID AND B.TurnoID = @IdTurno		
			end";

		public static readonly string BorrarAccionesCorrectivasTurno = @"
			DELETE FROM AccionCorrectivaTurnoEnvasado
			WHERE TurnoID = @IdTurno AND CreadaManual = 0
		";

		public static readonly string BorrarAccionCorrectiva = @"
			DELETE FROM AccionCorrectivaTurnoEnvasado
			WHERE AccionCorrectivaID = @IdAccionCorrectiva
		";

		public static readonly string ObtenerAccionesCorrectivasFiltro = @"
			SELECT	AC.AccionCorrectivaID,
					T.IdLinea,
					AC.TurnoID,
					TurnoFecha = T.FechaTurno,
					IdTipoTurno = T.IdTipoTurno,
					AC.MaquinaID,
					MaquinaNombre = M.Descripcion,
					AC.ParoID,
					AC.ComentarioParo,
					Duracion = Convert(decimal(10,3), AC.Duracion),
					PerdidaRendimiento = Convert(decimal(6,3), AC.PerdidaRendimiento),
					AC.Responsable,
					AC.AccionRealizada,
					AC.Estado,
					AC.Observaciones,
					AC.OT,
					AC.CreadaManual,
					ComentarioTurno = ISNULL(T.Comentario, '')					
			FROM
			AccionCorrectivaTurnoEnvasado AC
			JOIN (
				SELECT SHC_WORK_SCHED_DAY_PK, IdLinea, FechaTurno, IdTipoTurno, InicioTurno, Comentario
				FROM ConsolidadoTurnos 
				WHERE SHC_WORK_SCHED_DAY_PK != 0 AND 
					IdLinea = ISNULL(@IdLinea, IdLinea) AND 
					(FechaTurno >= @FechaInicio AND FechaTurno < @FechaFin)) T on T.SHC_WORK_SCHED_DAY_PK = AC.TurnoID
			LEFT JOIN (SELECT DISTINCT CodigoMaquina, Descripcion FROM MaquinasEnvasado) M on M.CodigoMaquina = AC.MaquinaID
			ORDER BY T.FechaTurno DESC, T.IdTipoTurno, T.IdLinea";

		public static readonly string ObtenerDestinatariosEmail = @"
			SELECT  IdEmailAccionCorrectiva,
					Email,
					Nombre
			FROM AccionCorrectivaEmails
		";
	}
}
