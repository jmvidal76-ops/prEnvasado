using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Services.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.Produccion
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProduccionController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IProduccionService _produccionService;

        public ProduccionController(IConfiguration configuration, IProduccionService produccionService)
        {
            _configuration = configuration;
            _produccionService = produccionService;
        }

        /// <summary>
        /// Método que devuelve los contadores de producción de las máquinas del turno
        /// </summary>
        /// <param name="idTurno">Id del turno</param>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ProduccionMaquinasTurno")]
        [HttpGet]
        public JsonResult ObtenerProducionMaquinasTurno(int idTurno)
        {
            var _result = _produccionService.ObtenerProduccionMaquinasTurno(idTurno);

            return new JsonResult(_result);
        }
    }
}