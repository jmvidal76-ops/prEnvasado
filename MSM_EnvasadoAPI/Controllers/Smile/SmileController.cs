using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Models.Smile;
using MSM_EnvasadoAPI.Services.Smile;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.Smile
{
    [Route("api/[controller]")]
    [ApiController]
    public class SmileController: ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ISmileService _SmileService;

        public SmileController(IConfiguration configuration, ISmileService SmileService)
        {
            _configuration = configuration;
            _SmileService = SmileService;
        }

        /// <summary>
        /// Método que obtiene todas las peticiones MMPP con Smile. Si no pasamos la linea obtiene todas
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ObtenerPeticionesMMPPSmile")]
        [HttpGet]
        public IActionResult ObtenerPeticionesMMPPSmile(DateTime fechaIni, DateTime fechaFin, string IdLinea)
        {
            try
            {
                IdLinea = string.IsNullOrEmpty(IdLinea) ? "" : IdLinea; //Si no pasamos la linea obtiene todas
                var result = _SmileService.ObtenerPeticionesMMPPSmile(fechaIni, fechaFin, IdLinea);

                object apiResponseDTO = Utils.crearApiRespuesta(result);
                return Ok(apiResponseDTO);
            }
            catch (Exception ex)
            {
                return Ok(new RespuestaApi_DTO<Object>(ex));
            }
        }

        /// <summary>
        /// Método que obtiene las peticiones MMPP con Smile. Según parametros que se pasen. Si algún parámetro está inicializado, no lo tendrá en cuenta.
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ObtenerPeticionesMMPPSmilePorParametros")]
        [HttpGet]
        public IActionResult ObtenerPeticionesMMPPSmilePorParametros(int idSolicitud, string SSCC, string idLinea, string idMaterial)
        {
            try
            {
                idLinea = string.IsNullOrEmpty(idLinea) ? "" : idLinea;
                SSCC = string.IsNullOrEmpty(SSCC) ? "" : SSCC;
                idMaterial = string.IsNullOrEmpty(idMaterial) ? "" : idMaterial;

                var result = _SmileService.ObtenerPeticionesMMPPSmilePorParametros(idSolicitud, SSCC, idLinea, idMaterial);

                object apiResponseDTO = Utils.crearApiRespuesta(result);
                return Ok(apiResponseDTO);
            }
            catch (Exception ex)
            {
                return Ok(new RespuestaApi_DTO<Object>(ex));
            }
        }

        /// <summary>
        /// Método que obtiene todas las peticiones MMPP completadas con Smile
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ObtenerSolicitudCompletadaSmile")]
        [HttpGet]
        public IActionResult ObtenerSolicitudCompletadaSmile(int idSolicitud)
        {
            try
            {
                var result = _SmileService.ObtenerSolicitudCompletadaSmile(idSolicitud);

                object apiResponseDTO = Utils.crearApiRespuesta(result);
                return Ok(apiResponseDTO);
            }
            catch (Exception ex)
            {
                return Ok(new RespuestaApi_DTO<Object>(ex));
            }
        }

        /// <summary>
        /// Método que actualiza el estado de la solicitud de MMPP Smile.
        /// </summary>
        /// <returns>Resultado de la operación (true/false)</returns>
        [Route("ActualizarEstadoPeticionSmile")]
        [HttpPatch]
        public IActionResult ActualizarEstadoPeticionSmile(long idPeticion, int idEstadoSolicitud, string usuario)
        {
            try
            {
                var result = _SmileService.ActualizarEstadoPeticionSmile(idPeticion, idEstadoSolicitud, usuario);

                object apiResponseDTO = Utils.crearApiRespuesta(result);
                return Ok(apiResponseDTO);
            }
            catch (Exception ex)
            {
                return Ok(new RespuestaApi_DTO<Object>(ex));
            }
        }

        /// <summary>
        /// Método que obtiene el stock Smile disponible del producto que se le pasa.
        /// </summary>
        /// IdProducto y IdLinea son obligatorios.  
        /// IdMaterial se pasa para filtrar solo por ese IdMaterial de todos los resultados
        /// Maquinas son los equipos de las Zona que hace la solicitud
        /// Agrupar es para dar el sumatorio de todo lo relacionado con ese cada Material, tenga o no tengan EAN
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ObtenerStockMMPPSmile")]
        [HttpGet]
        public IActionResult ObtenerStockMMPPSmile(string idProducto, string idLinea, string zona, string idMaterial, string idZona, bool agruparMMPP)
        {
            try
            {
                var result = _SmileService.ObtenerStockMMPPSmile(idProducto, idLinea, idMaterial, idZona, agruparMMPP);

                object apiResponseDTO = Utils.crearApiRespuesta(result);
                return Ok(apiResponseDTO);
            }
            catch (Exception ex)
            {
                return Ok(new RespuestaApi_DTO<Object>(ex));
            }
        }

        /// <summary>
        /// Método para crear solicitudes de MMPP a Smile
        /// </summary>
        /// <returns>bool</returns>
        [Route("CrearSolicitudSmile")]
        [HttpPost]
        public IActionResult CrearSolicitudSmile(SolicitudMision_DTO solicitud)
        {
            try
            {
                var result = _SmileService.CrearSolicitudSmile(solicitud);

                object apiResponseDTO = Utils.crearApiRespuesta(result);
                return Ok(apiResponseDTO);
            }
            catch (Exception ex)
            {
                return Ok(new RespuestaApi_DTO<Object>(ex));
            }
        }


        /// <summary>
        /// Pasa un procedimiento para enviar solicitudes
        /// </summary>
        /// <returns>bool</returns>
        [Route("EnviarSolicitudes")]
        [HttpPost]
        public IActionResult EnviarSolicitudes()
        {
            try
            {
                var result = _SmileService.EnviarSolicitudes();

                object apiResponseDTO = Utils.crearApiRespuesta(result);
                return Ok(apiResponseDTO);
            }
            catch (Exception ex)
            {
                return Ok(new RespuestaApi_DTO<Object>(ex));
            }
        }

        /// <summary>
        /// Obtenemos datos del maestro MaestroClaseMMPPUbicacion por IdUbicacion
        /// </summary>
        /// <returns>IActionResult</returns>
        [Route("ObtenerDatosMaestroClaseSubClaseMMPPUbicacion")]
        [HttpGet]
        public IActionResult ObtenerDatosMaestroClaseSubClaseMMPPUbicacion(string idLinea)
        {
            try
            {
                var result = _SmileService.ObtenerDatosMaestroClaseSubClaseMMPPUbicacion(idLinea);

                object apiResponseDTO = Utils.crearApiRespuesta(result);
                return Ok(apiResponseDTO);
            }
            catch (Exception ex)
            {
                return Ok(new RespuestaApi_DTO<Object>(ex));
            }
        }

        /// <summary>
        /// Obtenemos datos del maestro MaestroClaseMMPPUbicacion por LInea y Material
        /// </summary>
        /// <returns>IActionResult</returns>
        [Route("ObtenerDatosMaestroClaseSubClaseMMPPUbicacionMaterial")]
        [HttpGet]
        public IActionResult ObtenerDatosMaestroClaseSubClaseMMPPUbicacionMaterial(string idlinea, string idMaterial)
        {
            try
            {
                var result = _SmileService.ObtenerDatosMaestroClaseSubClaseMMPPUbicacion(idlinea, idMaterial);

                object apiResponseDTO = Utils.crearApiRespuesta(result);
                return Ok(apiResponseDTO);
            }
            catch (Exception ex)
            {
                return Ok(new RespuestaApi_DTO<Object>(ex));
            }
        }
    }
}
