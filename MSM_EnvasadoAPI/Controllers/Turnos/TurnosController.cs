using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Models.Turnos;
using MSM_EnvasadoAPI.Services.General;
using MSM_EnvasadoAPI.Services.Turnos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.Turnos
{
    [Route("api/[controller]")]
    [ApiController]
    public class TurnosController: ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ITurnosService _turnosService;
        private readonly IGeneralService _generalService;

        public TurnosController(IConfiguration configuration, ITurnosService turnosService, IGeneralService generalService)
        {
            _configuration = configuration;
            _turnosService = turnosService;
            _generalService = generalService;
        }

        /// <summary>
        /// Método que obtiene los datos consolidados de los turnos de la línea especificada y comprendido entre dos fechas
        /// </summary>
        /// <param name="linea">Id de la línea</param>
        /// <param name="fechaInicio"></param>
        /// <param name="fechaFin"></param>
        /// <param name="turnosNoPlanif"></param>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ObtenerTurnosConsolidados")]
        [HttpGet]
        public JsonResult ObtenerTurnosConsolidados(string linea, string fechaInicio, string fechaFin, bool turnosNoPlanif)
        {
            List<ConsolidadoTurnos_DTO> _result = _turnosService.ObtenerTurnosConsolidados(linea, fechaInicio, fechaFin, turnosNoPlanif, _generalService);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que actualiza el comentario de un turno
        /// </summary>
        /// <param name="datos"></param>
        /// <returns>Devuelve true/false según si falla o no</returns>
        [Route("ComentarioTurno")]
        [HttpPut]
        public bool ActualizarComentarioTurno(ConsolidadoTurnos_DTO datos)
        {
            bool _result = _turnosService.ActualizarComentarioTurno(datos);

            return _result;
        }

        /// <summary>
        /// Método que actualiza la fecha de modificación para saber si hay que hacer el recálculo del IC
        /// </summary>
        /// <param name="datos"></param>
        /// <returns>Devuelve true/false según si falla o no</returns>
        [Route("ActualizarFechaModifRecalculoIC")]
        [HttpPut]
        public bool ActualizarFechaModifRecalculoIC(ConsolidadoTurnos_DTO datos)
        {
            bool _result = _turnosService.ActualizarFechaModifRecalculoIC(datos);

            return _result;
        }

        /// <summary>
        /// Método que obtiene la duración del turno en horas
        /// </summary>
        /// <param name="idTurno"></param>
        /// <returns>Número de horas del turno</returns>
        [Route("ObtenerDuracionTurno")]
        [HttpGet]
        public JsonResult ObtenerDuracionTurno(int idTurno)
        {
            float _result = _turnosService.ObtenerDuracionTurno(idTurno);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene el semáforo de un turno
        /// </summary>
        /// <param name="idTurno"></param>
        /// <returns>Color HEX del semáforo del turno</returns>
        [Route("SemaforoTurno")]
        [HttpGet]
        public JsonResult ObtenerSemaforoTurno(int idTurno)
        {
            string _result = _turnosService.ObtenerSemaforoTurno(idTurno);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene el semáforo de arranque WO de un turno
        /// </summary>
        /// <param name="idTurno"></param>
        /// <returns>Color HEX del semáforo</returns>
        [Route("SemaforoArranqueWOTurno")]
        [HttpGet]
        public JsonResult ObtenerSemaforoArranqueWOTurno(int idTurno)
        {
            string _result = _turnosService.ObtenerSemaforoArranqueWOTurno(idTurno, _generalService);

            return new JsonResult(_result);
        }
        
        /// <summary>
        /// Método que obtiene el semáforo de finalización WO de un turno
        /// </summary>
        /// <param name="idTurno"></param>
        /// <returns>Color HEX del semáforo</returns>
        [Route("SemaforoFinalizacionWOTurno")]
        [HttpGet]
        public JsonResult ObtenerSemaforoFinalizacionWOTurno(int idTurno)
        {
            string _result = _turnosService.ObtenerSemaforoFinalizacionWOTurno(idTurno, _generalService);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene el comentario de un turno
        /// </summary>
        /// <param name="idTurno"></param>
        /// <returns>Comentario del turno</returns>
        [Route("ComentarioTurno")]
        [HttpGet]
        public JsonResult ObtenerComentarioTurno(int idTurno)
        {
            string _result = _turnosService.ObtenerComentarioTurno(idTurno);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que actualiza el OEE Objetivo y el OEE Critico de un turno
        /// </summary>
        /// <param name="datos"></param>
        /// <returns>Devuelve true/false según si falla o no</returns>
        [Route("ActualizarOEEObjetivoCriticoTurno")]
        [HttpPut]
        public bool ActualizarOEEObjetivoCriticoTurno(ConsolidadoTurnos_DTO datos)
        {
            bool _result = _turnosService.ActualizarOEEObjetivoCriticoTurno(datos);

            return _result;
        }

        /// <summary>
        /// Método que obtiene los datos consolidados de los turnos de la línea especificada y por la fecha de turno
        /// </summary>
        /// <param name="linea">Id de la línea</param>
        /// <param name="fecha"></param>
        /// <param name="idTipoTurno"></param>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ObtenerConsolidadoTurnosPorLineaFechaTipoTurno")]
        [HttpGet]
        public JsonResult ObtenerConsolidadoTurnosPorLineaFechaTipoTurno(string linea, string fecha, int idTipoTurno)
        {
            var _result = _turnosService.ObtenerConsolidadoTurnosPorLineaFechaTipoTurno(linea, fecha, idTipoTurno, _generalService);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que crea un registro de consolidado de turno
        /// </summary>
        /// <param name="datos"></param>
        /// <returns>Devuelve true/false según si falla o no</returns>
        [Route("CrearConsolidadoTurno")]
        [HttpPost]
        public bool CrearConsolidadoTurno(ConsolidadoTurnos_DTO datos)
        {
            bool _result = _turnosService.CrearConsolidadoTurno(datos);

            return _result;
        }

        /// <summary>
        /// Método que actualiza el idTurno
        /// </summary>
        /// <param name="datos"></param>
        /// <returns>Devuelve true/false según si falla o no</returns>
        [Route("ActualizarIdTurno")]
        [HttpPut]
        public bool ActualizarIdTurno(ConsolidadoTurnos_DTO datos)
        {
            bool _result = _turnosService.ActualizarIdTurno(datos);

            return _result;
        }

        /// <summary>
        /// Método que obtiene los datos del turno especificado
        /// </summary>
        /// <param name="idTurno">Id del turno</param>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ObtenerTurnoOEE")]
        [HttpGet]
        public JsonResult ObtenerTurnoOEE(int idTurno)
        {
            TurnosOEE_DTO _result = _turnosService.ObtenerTurnoOEE(idTurno);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que actualiza los datos del consolidado y el semáforo de un turno
        /// </summary>
        /// <param name="datos"></param>
        /// <returns>Devuelve true/false según si falla o no</returns>
        [Route("ActualizarConsolidadoTurno")]
        [HttpPut]
        public bool ActualizarConsolidadoTurno(ConsolidadoTurnos_DTO datos)
        {
            bool _result = _turnosService.ActualizarConsolidadoTurno(datos);

            return _result;
        }

        /// <summary>
        /// Método que actualiza el IC de una línea y un grupo
        /// </summary>
        /// <param name="datos"></param>
        /// <returns>Devuelve true/false según si se ha podido actualizar o no</returns>
        [Route("ActualizarICPorLineaGrupo")]
        [HttpPut]
        public bool ActualizarICPorLineaGrupo(ConsolidadoTurnos_DTO datos)
        {
            bool _result = _turnosService.ActualizarICPorLineaGrupo(datos);

            return _result;
        }

        /// <summary>
        /// Método que obtiene el idTurno anterior a uno especificado
        /// </summary>
        /// <param name="idTurno"></param>
        /// <returns>Id turno anterior</returns>
        [Route("ObtenerIdTurnoAnterior")]
        [HttpGet]
        public JsonResult ObtenerIdTurnoAnterior(int idTurno)
        {
            int _result = _turnosService.ObtenerIdTurnoAnterior(idTurno);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene el id del turno planificado anterior a la fecha especificada (filtrando por linea)
        /// </summary>
        /// <param name="idLinea"> Id de la linea del turno</param>
        /// <param name="fecha"> Fecha actual, para obtener el turno anterior a ella</param>
        /// <returns>Id turno anterior</returns>
        [Route("ObtenerIdTurnoAnteriorFechaLinea")]
        [HttpGet]
        public JsonResult ObtenerIdTurnoAnteriorFechaLinea(string idLinea, string fecha)
        {
            var fechaDT = Convert.ToDateTime(fecha);

            int _result = _turnosService.ObtenerIdTurnoAnteriorFechaLinea(idLinea, fechaDT);

            return new JsonResult(_result);
        }


        /// <summary>
        /// Método que obtiene los turnos y sus breaks de un rango de fechas, o de un turno concreto con su id o el turno que corresponde a una fecha
        /// </summary>
        /// <param name="idTurno"></param>
        /// <param name="idLinea"></param>
        /// <param name="fechaActual"></param>
        /// <param name="fechaInicio"></param>
        /// <param name="fechaFin"></param>
        /// <returns>Lista con los datos</returns>
        [Route("breaks")]
        [HttpGet]
        public IActionResult ObtenerTurnosConBreaks(int? idTurno = null, string idLinea = null, DateTime? fechaActual = null, DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            var _result = _turnosService.ObtenerTurnosConBreaks(idTurno, idLinea, fechaActual, fechaInicio, fechaFin);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene el turno siguiente o anterior a un turno dado
        /// </summary>
        /// <param name="anterior"></param>
        /// <param name="idTurno"></param>
        /// <param name="idLinea"></param>
        /// <param name="fechaActual"></param>
        /// <returns>Lista con los datos</returns>
        [Route("breaksConsecutivo")]
        [HttpGet]
        public IActionResult ObtenerTurnoConBreakConsecutivo(bool anterior, int? idTurno = null, string idLinea = null, DateTime? fechaActual = null)
        {
            var _result = _turnosService.ObtenerTurnoConBreakConsecutivo(anterior, idTurno, idLinea, fechaActual);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene los datos consolidados del turno especificado
        /// </summary>
        /// <param name="idTurno"></param>
        /// <returns>Objeto con los datos solicitados</returns>
        [Route("ObtenerConsolidadoTurnosPorIdTurno")]
        [HttpGet]
        public JsonResult ObtenerConsolidadoTurnosPorIdTurno(int idTurno)
        {
            var _result = _turnosService.ObtenerConsolidadoTurnosPorIdTurno(idTurno, _generalService);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene datos de relevo turno oficiales
        /// </summary>
        /// <param name="idConsolidadoTurno"></param>
        /// <param name="idZona"></param>
        /// <returns>Objeto con los datos solicitados</returns>
        [Route("ObtenerRelevoTurnoOficiales")]
        [HttpGet]
        public IActionResult ObtenerRelevoTurnoOficiales(int idConsolidadoTurno, string idZona)
        {
            var _result = _turnosService.ObtenerRelevoTurnoOficiales(idConsolidadoTurno, idZona);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene listado de relevos turno oficiales por parametros
        /// </summary>
        /// <param name="idLinea"></param>
        /// <param name="idZona"></param>
        /// <param name="fechaDesde"></param>
        /// <param name="fechaHasta"></param>
        /// <returns>Objeto con los datos solicitados</returns>
        [Route("ObtenerRelevosTurnosOficiales")]
        [HttpGet]
        public IActionResult ObtenerRelevosTurnosOficiales(string idLinea, string idZona, DateTime fechaDesde, DateTime fechaHasta)
        {
            var _result = _turnosService.ObtenerRelevosTurnosOficiales(idLinea, idZona, fechaDesde, fechaHasta);

            return new JsonResult(_result);             
        }

        /// <summary>
        /// Método actualiza notas y oficial de relevo turno oficiales
        /// </summary>
        /// <param name="turno"></param>
        /// <returns>Objeto con los datos solicitados</returns>
        [Route("ActualizarRelevoTurnoOficiales")]
        [HttpPut]
        public IActionResult ActualizarRelevoTurnoOficiales(RelevoTurnoOficiales_DTO turno)
        {
            var _result = _turnosService.ActualizarRelevoTurnoOficiales(turno.IdConsolidadoTurno, turno.IdZona, turno.Notas, turno.Oficial);
            return new JsonResult(_result);
        }

        /// <summary>
        /// Activa el turno que no esta planificado para añadir notas
        /// </summary>
        /// <param name="turno"></param>
        /// <returns>Objeto con los datos solicitados</returns>
        [Route("ActivarRelevoTurnoOficiales")]
        [HttpPut]
        public IActionResult ActivarRelevoTurnoOficiales(RelevoTurnoOficiales_DTO turno)
        {
            try
            {
                var _result = _turnosService.ActivarRelevoTurnoOficiales(turno.IdConsolidadoTurno, turno.IdZona);
                return new JsonResult(_result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Método que obtiene el OEE de un turno
        /// </summary>
        /// <param name="idTurno"></param>
        /// <returns>OEE del turno</returns>
        [Route("OEETurno")]
        [HttpGet]
        public JsonResult ObtenerOEETurno(int idTurno)
        {
            double _result = _turnosService.ObtenerOEETurno(idTurno);

            return new JsonResult(_result);
        }
    }
}
