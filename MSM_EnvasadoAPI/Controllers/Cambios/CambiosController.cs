using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Services.Cambios;
using MSM_EnvasadoAPI.Services.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.Cambios
{
    [Route("api/[controller]")]
    [ApiController]
    public class CambiosController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ICambiosService _cambiosService;
        private readonly IGeneralService _generalService;

        public CambiosController(IConfiguration configuration, ICambiosService cambiosService, IGeneralService generalService)
        {
            _configuration = configuration;
            _cambiosService = cambiosService;
            _generalService = generalService;
        }

        /// <summary>
        /// Método que devuelve las ordenes de cambio que coincidan con los filtros proporcionados
        /// </summary>
        /// <param name="idLinea">Id de la linea</param>
        /// <param name="idTipoTurno">Id del tipo del turno (mañana, tarde...)</param>
        /// <param name="fechaTurno">Fecha del turno</param>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("CambiosFiltro")]
        [HttpGet]
        public JsonResult ObtenerCambiosFiltro(string idLinea, int idTipoTurno, string fechaTurno)
        {
            var fechaTurnoDT = Convert.ToDateTime(fechaTurno);

            var _result = _cambiosService.ObtenerCambiosFiltro(idLinea, idTipoTurno, fechaTurnoDT, _generalService);

            return new JsonResult(_result);
        }
    }
}