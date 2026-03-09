using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Models.Planificador;
using MSM_EnvasadoAPI.Services.General;
using MSM_EnvasadoAPI.Services.Planificador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.Planificador
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlanificadorController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IPlanificadorService _PlanificadorService;
        private readonly IGeneralService _GeneralService;

        public PlanificadorController(IConfiguration configuration, IPlanificadorService PlanificadorService, IGeneralService GeneralService)
        {
            _configuration = configuration;
            _PlanificadorService = PlanificadorService;
            _GeneralService = GeneralService;
        }

        /// <summary>
        /// Función para cargar datos de JDE a la tabla del planificador 'WOPlanificadasJDE'
        /// </summary>
        /// <param name="idPlanta">Id del elemento</param>
        /// <param name="fechaIni">Id del elemento</param>
        /// <param name="fechaFin">Id del elemento</param>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("CargarWOPlanificadasJDE")]
        [HttpGet]
        public IActionResult CargarWOPlanificadasJDE(string idPlanta, DateTime fechaIni, DateTime fechaFin)
        {
            try
            {
               _PlanificadorService.CargarWOPlanificadasJDE(idPlanta, fechaIni, fechaFin);
               return Ok();

            }catch(Exception e)
            {
               return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Método para actualizar con datos de JDE la tabla del planificador: 'WOPlanificadasJDE'
        /// </summary>      
        /// <returns>Lista JSONs con los datos solicitados</returns>
        [Route("WOPlanificadasJDE")]
        [HttpGet]
        public IActionResult ObtenerWOPlanificadasJDE()
        {
            try
            {
               var _result = _PlanificadorService.ObtenerWOPlanificadasJDE();
               return new JsonResult(_result);
            }
             catch(Exception e)
            {
               return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Método para actualizar los estados de los registros WOPlanificadasJDE
        /// Se actualizan en lote, y puede usarse una lista con los ids de registro, o con los IdJDE
        /// ///
        /// </summary>      
        /// <returns></returns>
        [Route("WOPlanificadasJDE/estados")]
        [HttpPut]
        public IActionResult ActualizarEstadosWOPlanificadasJDE([FromBody] dynamic body /*List<int> ids, [FromBody] int nuevoEstado*/)
        {
            try
            {
                int nuevoEstado = (int)body.nuevoEstado;
                List<int> ids = body.ids.ToObject<List<int>>();
                List<string> idsJDE = body.idsJDE.ToObject<List<string>>();
                string actualizadoPor = (string)body.actualizadoPor;

                var _result = true;
                if (ids.Count > 0 || idsJDE.Count > 0)
                {
                    _result = _PlanificadorService.ActualizarEstadosWOPlanificadasJDE(ids, idsJDE, nuevoEstado, actualizadoPor);
                }
                    
                return new JsonResult(_result);
            }
             catch(Exception e)
            {
               return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Función para procesaro los datos de WOSecuenciadasMES, añade las posibles nuevas WO Manuales, y actualiza los estados
        /// </summary>
        /// <param name="fechaIni">fecha Inicio del rango</param>
        /// <param name="fechaFin">fecha Fin (inclusiva) del rango</param>
        /// <returns></returns>
        [Route("ProcesarWOSecuenciadasMES")]
        [HttpGet]
        public IActionResult ProcesarWOSecuenciadasMES(DateTime fechaIni, DateTime fechaFin)
        {
            try
            {
                _PlanificadorService.ProcesarWOSecuenciadasMES(fechaIni, fechaFin);
                return Ok();

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Función para cargar datos de las 'WOSecuenciadasMES' al grid del planificador 
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("WOSecuenciadasMES")]
        [HttpGet]
        public IActionResult ObtenerWOSecuenciadasMES(DateTime fechaIni, DateTime fechaFin, string idLinea = null)
        {
            try
            {
                var _result = _PlanificadorService.ObtenerWOSecuenciadasMES(fechaIni, fechaFin, idLinea);
                return new JsonResult(_result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        ///*****
        /// </summary>      
        /// <returns>****</returns>
        [Route("WOSecuenciadasMES")]
        [HttpPost]
        public IActionResult InsertarWOSecuenciadasMES([FromBody] List<WOSecuenciadasMES_DTO> dtos)
        {
            try
            {
                var _result = true;
                if (dtos.Count > 0)
                {
                    _result = _PlanificadorService.InsertarWOSecuenciadasMES(dtos);
                }
                
                return new JsonResult(_result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Función para actualizar datos de las WOSecuenciadasMES
        /// </summary>      
        /// <returns>****</returns>
        [Route("WOSecuenciadasMES")]
        [HttpPut]
        public IActionResult ActualizarWOSecuenciadasMES([FromBody] List<WOSecuenciadasMES_DTO> dtos)
        {
            try
            {

                var _result = true;
                if (dtos.Count > 0)
                {
                    _result = _PlanificadorService.ActualizarWOSecuenciadasMES(dtos);
                }
                
                return new JsonResult(_result);

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Función para actualizar los Ids de MES de las WOSecuenciadasMES
        /// </summary>      
        /// <returns>****</returns>
        [Route("WOSecuenciadasMES/IdMES")]
        [HttpPut]
        public IActionResult ActualizarIdMESWOSecuenciadasMES([FromBody] Dictionary<int, string> datos, [FromQuery] string actualizadoPor)
        {
            try
            {

                var _result = true;
                if (datos.Count > 0)
                {
                    _result = _PlanificadorService.ActualizarIdMES_WOSecuenciadas(datos, actualizadoPor);
                }
                
                return new JsonResult(_result);

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Función para actualizar las fechas de la última exportación de las WOSecuenciadasMES
        /// </summary>      
        /// <returns>****</returns>
        [Route("WOSecuenciadasMES/FechaExportacion")]
        [HttpPut]
        public IActionResult ActualizarFechaExportacionWOSecuenciadasMES([FromBody] dynamic datos)
        {
            try
            {
                List<int> ids = datos.ids.ToObject<List<int>>();

                var _result = true;
                if (ids.Count > 0)
                {
                    _result = _PlanificadorService.ActualizaFechaExportacion_WOSecuenciadas(ids);
                }

                return new JsonResult(_result);

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        ///*****
        /// </summary>      
        /// <returns>****</returns>
        [Route("WOSecuenciadasMES/borrarLote")]
        [HttpPut]
        public IActionResult BorrarLoteWOSecuenciadasMES([FromBody] List<int> ids, [FromQuery] string actualizadoPor)
        {
            try
            {
                var _result = true;
                if (ids.Count > 0)
                {
                    _result = _PlanificadorService.BorrarWOSecuenciadasMES(ids, actualizadoPor);
                }
                return new JsonResult(_result);

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Función para obtener las WO que se exportarán a MES 
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ExportarWO")]
        [HttpGet]
        public IActionResult ExportarWO(DateTime fechaInicio, DateTime fechaFin, string lineas)
        {
            try
            {
                List<string> wosModificadas;

                var _result = _PlanificadorService.ExportarWO(fechaInicio, fechaFin, lineas, out wosModificadas);

                var tipo = _result.GetType();
                var tipoGenerico = typeof(RespuestaApi_DTO<>).MakeGenericType(tipo);
                var respuesta = (RespuestaApi_DTO<List<ExportarWO_DTO>>)Activator.CreateInstance(tipoGenerico, _result);

                respuesta.Message = String.Join(';', wosModificadas);

                return Ok(
                    respuesta);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Función para generar el excel y el pdf con el informe de la planificacion semanal
        /// </summary>
        /// <returns></returns>
        [Route("GenerarInformePlanificacion")]
        [HttpGet]
        public IActionResult GenerarInformePlanificacion(int semana, int anio, bool borrador = false)
        {
            try
            {
                _PlanificadorService.GenerarInformePlanificacion(semana, anio, borrador, _GeneralService);                
                return Ok();                
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        ///// <summary>
        /////*****
        ///// </summary>      
        ///// <returns>****</returns>
        //[Route("WOSecuenciadasMES/{id}")]
        //[HttpDelete]
        //public IActionResult BorrarWOSecuenciadasMES(int id)
        //{
        //    try
        //    {
        //        var _result = true;                
        //        _result = _PlanificadorService.BorrarWOSecuenciadaMES(id);

        //        return new JsonResult(_result);

        //    }
        //    catch(Exception e)
        //    {
        //        return BadRequest(e.Message);
        //    }
        //}

        /// <summary>
        /// Método para obtener la configuracion del planificador
        /// </summary>      
        /// <returns>Lista JSONs con los datos solicitados</returns>
        [Route("Configuracion")]
        [HttpGet]
        public  JsonResult ObtenerConfiguracion()
        {
            var _result =_PlanificadorService.ObtenerConfiguracion();
            return new JsonResult(_result);
        }

        /// <summary>
        /// Método para actualizar la configuracion del planificador
        /// </summary>      
        /// <returns>El objeto modificado</returns>
        [Route("Configuracion")]
        [HttpPut]
        public IActionResult ActualizarConfiguracion(Configuracion_DTO dto)
        {
            if (dto == null)
            {
                return BadRequest("PLANIFICADOR_ERROR_ACTUALIZANDO_CONFIGURACION");
            }
            
            var _result =_PlanificadorService.ActualizarConfiguracion(dto);

            if (_result == null)
            {
                return NotFound("PLANIFICADOR_ERROR_ACTUALIZANDO_CONFIGURACION");
            }

            return new JsonResult(_result);
        }

        /// <summary>
        /// Función para obtener las fechas de ultima produccion de Llenadora en las lineas de la planta
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("UltimasProducciones")]
        [HttpGet]
        public IActionResult ObtenerUltimasProduccionesLinea(DateTime fecha)
        {
            try
            {
                var _result = _PlanificadorService.ObtenerUltimasProduccionesLineas(fecha); 
                return new JsonResult(_result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        /// <summary>
        /// Función para obtener los productos existentes en SIGI
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ProductosSIGI")]
        [HttpGet]
        public IActionResult ObtenerProductosSIGI()
        {
            try
            {
                var _result = _PlanificadorService.ObtenerProductosSIGI(); 
                return new JsonResult(_result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        #region JustificacionesExportacion

        /// <summary>
        /// Método para obtener las justificaciones de exportación
        /// </summary>      
        /// <returns>Lista JSONs con los datos solicitados</returns>
        [Route("JustificacionesExportacion")]
        [HttpGet]
        public IActionResult ObtenerJustificacionesExportacion(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            try
            {
                var _result = _PlanificadorService.ObtenerJustificacionesExportacion(fechaDesde, fechaHasta);

                object apiResponseDTO = Utils.crearApiRespuesta(_result);

                return Ok(apiResponseDTO);
            }
            catch (Exception ex)
            {
                return Ok(
                    new RespuestaApi_DTO<Object>(ex));
            }
        }

        /// <summary>
        /// Método para crear una justificacion de exportación
        /// </summary>      
        [Route("JustificacionesExportacion")]
        [HttpPost]
        public IActionResult CrearJustificacionExportacion(JustificacionExportacion_DTO item)
        {
            try
            {
                _PlanificadorService.CrearJustificacionExportacion(item);

                object apiResponseDTO = Utils.crearApiRespuesta(true);

                return Ok(apiResponseDTO);
            }
            catch (Exception ex)
            {
                return Ok(
                    new RespuestaApi_DTO<Object>(ex));
            }
        }

        /// <summary>
        /// Método para actualizar una justificacion de exportación
        /// </summary>      
        [Route("JustificacionesExportacion")]
        [HttpPut]
        public IActionResult ActualizarJustificacionExportacion(JustificacionExportacion_DTO item)
        {
            try
            {
                _PlanificadorService.ActualizarJustificacionExportacion(item);

                object apiResponseDTO = Utils.crearApiRespuesta(true);

                return Ok(apiResponseDTO);
            }
            catch (Exception ex)
            {
                return Ok(
                    new RespuestaApi_DTO<Object>(ex));
            }
        }

        /// <summary>
        /// Método para eliminar una justificacion de exportación
        /// </summary>      
        [Route("JustificacionesExportacion/{id}")]
        [HttpDelete]
        public IActionResult EliminarJustificacionExportacion(int id)
        {
            try
            {
                _PlanificadorService.EliminarJustificacionExportacion(id);

                object apiResponseDTO = Utils.crearApiRespuesta(true);

                return Ok(apiResponseDTO);
            }
            catch (Exception ex)
            {
                return Ok(
                    new RespuestaApi_DTO<Object>(ex));
            }
        }

        #endregion
    }
}
    