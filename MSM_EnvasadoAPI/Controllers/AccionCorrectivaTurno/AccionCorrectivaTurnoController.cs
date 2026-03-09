using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Models.AccionCorrectivaTurno;
using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Services.AccionCorrectivaTurno;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.AccionCorrectivaTurno
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccionCorrectivaTurnoController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IAccionCorrectivaTurnoService _accionCorrectivaTurnoService;

        public AccionCorrectivaTurnoController(IConfiguration configuration, IAccionCorrectivaTurnoService accionCorrectivaTurnoService)
        {
            _configuration = configuration;
            _accionCorrectivaTurnoService = accionCorrectivaTurnoService;
        }

        /// <summary>
        /// Método que obtiene las AccionesCorrectivas de un turno.
        /// </summary>
        /// <param name="idTurno">Id del turno</param>
        /// <returns>Lista con los datos solicitados</returns>        
        [HttpGet]
        public JsonResult ObtenerAccionCorrectivaTurno([FromQuery] int idTurno)
        {
            var _result = _accionCorrectivaTurnoService.ObtenerAccionCorrectivaTurno(idTurno);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que crea las acciones correctivas automáticas para un turno. Se crean de las 3 máquinas con más impacto de paros, con sus 2 paros más grandes
        /// </summary>
        /// <param name="idTurno">Id del turno</param>
        /// /// <param name="creadoPor">nombre del usuario que realiza la carga/creación</param>
        /// <returns>Lista con los datos solicitados</returns>        
        [HttpGet]
        [Route("CrearAutomaticas")]
        public IActionResult CrearAccionesCorrectivasTurnoAuto([FromQuery] int idTurno, [FromQuery] string creadoPor)
        {
            try
            {
                int resultado = _accionCorrectivaTurnoService.CrearAccionesCorrectivasAuto(idTurno, creadoPor);

                return Ok(resultado);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Método que crea una acción correctiva manual
        /// </summary>
        /// <param name="accion">La accion correctiva a crear</param>
        /// <returns></returns>   
        [HttpPost]
        public IActionResult CrearAccionCorrectivaManual(AccionCorrectivaTurno_DTO accion)
        {
            try
            {
                int resultado = _accionCorrectivaTurnoService.CrearAccionCorrectivaManual(accion);
                return Ok(resultado);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Método que obtiene las AccionesCorrectivas que correspondan a un filtro
        /// </summary>
        /// <param name="idLinea">Id de la línea</param>
        /// <param name="fechaInicio">fecha de inicio del rango</param>
        /// <param name="fechaFin">fecha de fin del rango</param>
        /// <returns>Lista con los datos solicitados</returns>   
        [HttpGet]
        [Route("Filtro")]
        public JsonResult ObtenerAccionCorrectivaFiltro(string idLinea, string fechaInicio, string fechaFin)
        {
            DateTime fInicioDT = Convert.ToDateTime(fechaInicio);
            DateTime fFinDT = Convert.ToDateTime(fechaFin);

            var _result = _accionCorrectivaTurnoService.ObtenerAccionCorrectivaFiltro(idLinea, fInicioDT, fFinDT);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que elimina las AccionesCorrectivas automáticas de un turno (mantiene las manuales)
        /// </summary>
        /// <param name="idTurno">Id del turno</param>
        /// <returns>Resultado del borrado (true/false)</returns>
        [HttpDelete]
        [Route("BorrarPorTurno")]
        public JsonResult BorrarAccionCorrectivaTurno(int idTurno)
        {
            var _result = _accionCorrectivaTurnoService.BorrarAccionCorrectivaTurno(idTurno);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que elimina una acción correctiva
        /// </summary>
        /// <param name="idAccionCorrectiva">Id de la acción correctiva</param>
        /// <returns>Resultado del borrado (true/false)</returns>
        [HttpDelete]
        public JsonResult BorrarAccionCorrectiva(int idAccionCorrectiva)
        {
            var _result = _accionCorrectivaTurnoService.BorrarAccionCorrectiva(idAccionCorrectiva);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que actualiza la Accion Correctiva de un turno.
        /// </summary>
        /// <param name="datos">Datos de la acción correctiva a actualizar</param>
        /// /// <param name="actualizadoPor">nombre del usuario que realiza la edición</param>
        /// <returns>Resultado de la operación (true/false)</returns>
        [HttpPut]
        public JsonResult EditarAccionCorrectivaTurno([FromBody] AccionCorrectivaTurno_DTO datos, [FromQuery] string actualizadoPor)
        {
            var _result = _accionCorrectivaTurnoService.EditarAccionCorrectivaTurno(datos, actualizadoPor);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que actualiza la Accion Correctiva de un turno mediante el estándar JSON patch, permitiendo actualizaciones parciales.
        /// </summary>
        /// <param name="datos">Datos de la acción correctiva a actualizar</param>
        /// <param name="actualizadoPor">nombre del usuario que realiza la edición</param>
        /// <returns>Resultado de la operación (true/false)</returns>
        [HttpPatch]
        public IActionResult PatchAccionCorrectivaTurno([FromBody] List<MPatchOperation> datos, [FromQuery] string actualizadoPor)
        {
            try
            {
                var _result = _accionCorrectivaTurnoService.PatchAccionCorrectivaTurno(datos, actualizadoPor);

                return Ok(_result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }           
        }

        /// <summary>
        /// Método que actualiza la Accion Correctiva de un turno al cambiar su paro asociado.
        /// </summary>
        /// <param name="idParo">Datos de la acción correctiva a actualizar. Importa que venga el ParoID</param>
        /// <param name="actualizadoPor">nombre del usuario que realiza la edición</param>
        /// <returns>Resultado de la operación (true/false)</returns>
        [Route("EditarPorParo/{idParo}")]
        [HttpGet]
        public JsonResult EditarAccionCorrectivaTurnoPorParo(int idParo, [FromQuery] string actualizadoPor)
        {
            var _result = _accionCorrectivaTurnoService.EditarAccionCorrectivaTurnoPorParo(idParo, actualizadoPor);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene el listado de direcciones de email para acciones correctivas
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("Emails")]
        [HttpGet]
        public IActionResult ObtenerAccionCorrectivaEmails()
        {
            try
            {
                var _result = _accionCorrectivaTurnoService.ObtenerAccionCorrectivaEmails();

                return Ok(_result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}