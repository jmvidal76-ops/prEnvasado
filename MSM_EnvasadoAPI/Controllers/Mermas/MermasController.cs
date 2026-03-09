using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Services.Mermas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.Mermas
{
    [Route("api/[controller]")]
    [ApiController]
    public class MermasController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IMermasService _mermasService;

        public MermasController(IConfiguration configuration, IMermasService mermasService)
        {
            _configuration = configuration;
            _mermasService = mermasService;
        }

        /// <summary>
        /// Devuelve los datos de mermas para exportar a excel
        /// </summary>
        /// <param name="idLinea">Id de la linea</param>
        /// <param name="fechaInicio">fecha de inicio del rango</param>
        /// <param name="fechaFin">fecha de fin del rango</param>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("Excel")]
        [HttpGet]
        public IActionResult ObtenerMermasExcel(string idLinea, string fechaInicio, string fechaFin)
        {
            try
            {
                var fechaInicioDT = Convert.ToDateTime(fechaInicio);
                var fechaFinDT = Convert.ToDateTime(fechaFin);

                var _result = _mermasService.ObtenerMermasExcel(idLinea, fechaInicioDT, fechaFinDT);

                // Codigo para crear una variable RespuestaApi del tipo de _result automáticamente
                // sin tener que escribir el tipo (new RespuestaApi<DTO_MermasExcel> en este caso), para no tener que realizar el import de la clase
                // y para que sea reusable tal cual. Quería probar si era posible. DAJ
                object apiResponseDTO = Utils.crearApiRespuesta(_result);

                return Ok(apiResponseDTO);
            }
            catch (Exception ex)
            {
                return Ok(
                    new RespuestaApi_DTO<Object>(ex));
            }
        }
    }
}