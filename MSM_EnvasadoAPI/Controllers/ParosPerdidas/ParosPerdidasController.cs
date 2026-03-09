using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Services.ParosPerdidas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.ParosPerdidas
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParosPerdidasController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IParosPerdidasService _parosPerdidasService;

        public ParosPerdidasController(IConfiguration configuration, IParosPerdidasService parosPerdidasService)
        {
            _configuration = configuration;
            _parosPerdidasService = parosPerdidasService;
        }

        /// <summary>
        /// Método que obtiene el porcentaje de Paros y Perdidas sin justificar de un turno
        /// </summary>
        /// <param name="idTurno">Id del turno</param>
        /// <returns>El porcentaje de paros sin justificar del turno</returns>
        [Route("PorcentajeSinJustificar")]
        [HttpGet]
        public JsonResult ObtenerPorcentajeSinJustificar(int idTurno)
        {
            decimal _result = _parosPerdidasService.ObtenerPorcentajeSinJustificar(idTurno);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que devuelve las 10 maquinas con mayores paros y perdidas de un turno, por mayor duración o por mayor nº de paros
        /// </summary>
        /// <param name="idTurno">Id del turno</param>
        /// <param name="porDuracion">Indica si el top 10 se hará según la mayor duracion del paro, o mayor nº de paros </param>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("RelevoTurno")]
        [HttpGet]
        public IActionResult ObtenerRelevoTurno(int idTurno, bool porDuracion)
        {
            try
            {
                var _result = _parosPerdidasService.ObtenerRelevoTurno(idTurno, porDuracion);

                object apiResponseDTO = Utils.crearApiRespuesta(_result);

                return Ok(apiResponseDTO);
            }
            catch(Exception ex)
            {
                return Ok(
                    new RespuestaApi_DTO<Object>(ex));
            }
        }
    }
}
