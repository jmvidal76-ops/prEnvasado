using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Models.Lotes;
using MSM_EnvasadoAPI.Services.Lotes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.Lotes
{
    [Route("api/[controller]")]
    [ApiController]
    public class LotesController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ILotesService _lotesService;

        public LotesController(IConfiguration configuration, ILotesService lotesService)
        {
            _configuration = configuration;
            _lotesService = lotesService;
        }

        /// <summary>
        /// Método que obtiene los datos de los lotes de materia prima de la WO especificada
        /// </summary>
        /// <param name="idWO">La WO</param>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("LotesMateriaPrima")]
        [HttpGet]
        public JsonResult ObtenerLotesMateriaPrima(string idWO)
        {
            var _result = _lotesService.ObtenerLotesMateriaPrima(idWO);

            return new JsonResult(_result);
        }
    }
}