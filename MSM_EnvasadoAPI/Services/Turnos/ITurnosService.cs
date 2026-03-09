using MSM_EnvasadoAPI.Models.Turnos;
using MSM_EnvasadoAPI.Services.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.Turnos
{
    public interface ITurnosService
    {
        bool ActualizarConsolidadoTurno(ConsolidadoTurnos_DTO datos);
        bool ActualizarICPorLineaGrupo(ConsolidadoTurnos_DTO datos);
        bool ActualizarIdTurno(ConsolidadoTurnos_DTO datos);
        bool ActualizarFechaModifRecalculoIC(ConsolidadoTurnos_DTO datos);
        bool ActualizarComentarioTurno(ConsolidadoTurnos_DTO datos);
        bool ActualizarOEEObjetivoCriticoTurno(ConsolidadoTurnos_DTO datos);
        bool CrearConsolidadoTurno(ConsolidadoTurnos_DTO datos);
        string ObtenerComentarioTurno(int idTurno);
        ConsolidadoTurnos_DTO ObtenerConsolidadoTurnosPorIdTurno(int idTurno, IGeneralService generalService);
        ConsolidadoTurnos_DTO ObtenerConsolidadoTurnosPorLineaFechaTipoTurno(string linea, string fecha, int idTipoTurno, IGeneralService generalService);
        float ObtenerDuracionTurno(int idTurno);
        int ObtenerIdTurnoAnterior(int idTurno);
        int ObtenerIdTurnoAnteriorFechaLinea(string idLinea, DateTime fecha);
        string ObtenerSemaforoTurno(int idTurno);
        string ObtenerSemaforoArranqueWOTurno(int idTurno, IGeneralService generalService);
        string ObtenerSemaforoFinalizacionWOTurno(int idTurno, IGeneralService generalService);
        List<TurnosConBreak_DTO> ObtenerTurnosConBreaks(int? idTurno, string idLinea, DateTime? fechaActual, DateTime? fechaInicio, DateTime? fechaFin);
        TurnosConBreak_DTO ObtenerTurnoConBreakConsecutivo(bool anterior, int? idTurno, string idLinea, DateTime? fechaActual);
        List<ConsolidadoTurnos_DTO> ObtenerTurnosConsolidados(string linea, string fechaInicio, string fechaFin, bool turnosNoPlanif, IGeneralService generalService);
        TurnosOEE_DTO ObtenerTurnoOEE(int idTurno);
        RelevoTurnoOficiales_DTO ObtenerRelevoTurnoOficiales(int idConsolidadoTurno, string idZona);
        List<RelevoTurnoOficiales_DTO> ObtenerRelevosTurnosOficiales(string idLinea, string idZona, DateTime fechaDesde, DateTime fechaHasta);
        string ActualizarRelevoTurnoOficiales(long idConsolidadoTurno, string idZona, string notas, string oficial);
        bool ActivarRelevoTurnoOficiales(long idConsolidadoTurno, string idZona);
        double ObtenerOEETurno(int idTurno);
    }
}
