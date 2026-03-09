using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Models.Envasado;
using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Services.Envasado;
using System;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.Envasado
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvasadoController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IEnvasadoService _envasadoService;

        public EnvasadoController(IConfiguration configuration, IEnvasadoService envasadoService)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _envasadoService = envasadoService ?? throw new ArgumentNullException(nameof(envasadoService));
        }

        /// <summary>
        /// Método que obtiene todas las peticiones MMPP. Si no pasamos la linea obtiene todas
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ObtenerPeticionesMMPPEnvasado")]
        [HttpGet]
        public async Task<IActionResult> ObtenerPeticionesMMPPEnvasado(DateTime fechaIni, DateTime fechaFin, string IdLinea, CancellationToken ct = default)
        {
            try
            {
                IdLinea ??= "";
                var result = await _envasadoService.ObtenerPeticionesMMPPEnvasado(fechaIni, fechaFin, IdLinea, ct);

                object apiResponseDTO = Utils.crearApiRespuesta(result);
                return Ok(apiResponseDTO);
            }
            catch (OperationCanceledException)
            {                
                return StatusCode(499, "La operación fue cancelada por el cliente.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new RespuestaApi_DTO<object>(ex));
            }

        }
        /// <summary>
        /// Método que obtiene el stock disponible del producto que se le pasa.
        /// </summary>
        /// IdProducto y IdLinea son obligatorios.  
        /// IdMaterial se pasa para filtrar solo por ese IdMaterial de todos los resultados
        /// Maquinas son los equipos de las Zona que hace la solicitud
        /// Agrupar es para dar el sumatorio de todo lo relacionado con ese cada Material, tenga o no tengan EAN
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ObtenerStockMMPPEnvasado")]
        [HttpGet]
        public async Task<IActionResult> ObtenerStockMMPPEnvasado(string idProducto, string idLinea, string idMaterial, string idZona, bool agruparMMPP, CancellationToken ct)
        {
            try
            {
                var result = await _envasadoService.ObtenerStockMMPPEnvasado(idProducto, idLinea, idMaterial, idZona, agruparMMPP, ct);

                object apiResponseDTO = Utils.crearApiRespuesta(result);
                return Ok(apiResponseDTO);
            }
            catch (OperationCanceledException)
            {
                return StatusCode(499, "Operación cancelada por el cliente.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new RespuestaApi_DTO<object>(ex));
            }
        }
        /// <summary>
        /// Método para crear solicitudes de MMPP
        /// </summary>
        /// <returns>bool</returns>
        [HttpPost]
        [Route("CrearSolicitudMMPPEnvasado")]
        [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status408RequestTimeout)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CrearSolicitudEnvasado(SolicitudEnvasadoMision_DTO solicitud, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            try
            {
                bool created = await _envasadoService.CrearSolicitudEnvasado(solicitud, ct);

                if (!created)
                {
                    // No hubo inserción.
                    return Problem(
                        detail: "No se pudo crear la solicitud. Revise que el material, la línea y la configuración de maestro/ubicaciones sean correctos.",
                        statusCode: StatusCodes.Status409Conflict,
                        title: "Conflicto al crear solicitud");
                }
                
                var payload = Utils.crearApiRespuesta(true);
                return CreatedAtAction(nameof(CrearSolicitudEnvasado), payload);
            }
            catch (OperationCanceledException)
            {
                // Cliente canceló la solicitud
                return Problem(
                    detail: "Operación cancelada por el cliente.",
                    statusCode: StatusCodes.Status408RequestTimeout,
                    title: "Cancelado");
            }
            catch (SqlException ex)
            {
                // Error de base de datos
                return Problem(
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Error SQL");
            }
            catch (Exception ex)
            {
                // Error inesperado
                return Problem(
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Error inesperado");
            }
        }
        /// <summary>
        /// Obtiene datos del maestro (Clase/SubClase/MMPP/Ubicación) por línea y material.
        /// </summary>
        /// <param name="idLinea">Línea (obligatorio)</param>
        /// <param name="idMaterial">Material (obligatorio)</param>
        /// <param name="ct">Token de cancelación</param>
        /// <returns>Listado de datos del maestro</returns>
        [HttpGet("ObtenerDatos_MaestroClasesUbicaciones")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), 499)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ObtenerDatos_MaestroClasesUbicaciones(
            string idLinea,
            string idMaterial,
            CancellationToken ct = default)
        {            
            if (string.IsNullOrWhiteSpace(idLinea))
                ModelState.AddModelError(nameof(idLinea), "El parámetro idLinea es obligatorio.");
            if (string.IsNullOrWhiteSpace(idMaterial))
                ModelState.AddModelError(nameof(idMaterial), "El parámetro idMaterial es obligatorio.");

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            try
            {
                var result = await _envasadoService.ObtenerDatos_MaestroClasesUbicaciones(idLinea, idMaterial, ct);
                var apiResponseDTO = Utils.crearApiRespuesta(result);
                return Ok(apiResponseDTO);
            }
            catch (OperationCanceledException)
            {                
                return StatusCode(499, new ProblemDetails
                {
                    Title = "Cancelado",
                    Detail = "La operación fue cancelada por el cliente."
                });
            }
            catch (Exception ex)
            {                
                return Problem(
                    detail: ex.Message,
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Error interno");
            }
        }
    }
}
