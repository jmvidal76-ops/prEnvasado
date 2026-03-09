using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Services.Arranques;
using MSM_EnvasadoAPI.Services.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.Arranques
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArranquesController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IArranquesService _arranquesService;
        private readonly IGeneralService _generalService;

        public ArranquesController(IConfiguration configuration, IArranquesService arranquesService, IGeneralService generalService)
        {
            _configuration = configuration;
            _arranquesService = arranquesService;
            _generalService = generalService;
        }

        /// <summary>
        /// Método que devuelve las ordenes de arranque que coincidan con los filtros proporcionados
        /// </summary>
        /// <param name="idLinea">Id de la linea</param>
        /// <param name="idTipoTurno">Id del tipo del turno (mañana, tarde...)</param>
        /// <param name="fechaTurno">Fecha del turno</param>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ArranquesFiltro")]
        [HttpGet]
        public JsonResult ObtenerArranquesFiltro(string idLinea, int idTipoTurno, string fechaTurno)
        {
            var fechaTurnoDT = Convert.ToDateTime(fechaTurno);

            var _result = _arranquesService.ObtenerArranquesFiltro(idLinea, idTipoTurno, fechaTurnoDT, _generalService);

            return new JsonResult(_result);
        }
    }
}