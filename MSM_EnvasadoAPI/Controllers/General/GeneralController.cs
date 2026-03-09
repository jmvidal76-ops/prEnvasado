using Microsoft.AspNetCore.Mvc;
using MSM_EnvasadoAPI.Services.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.General
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneralController : ControllerBase
    {
        private readonly IGeneralService _GeneralService;

        public GeneralController(IGeneralService GeneralService)
        {
            _GeneralService = GeneralService;
        }

        /// <summary>
        /// Función para cargar la lista de colores semáforo
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ColoresSemaforo")]
        [HttpGet]
        public IActionResult ObtenerColoresSemaforo()
        {
            try
            {
                return new JsonResult(_GeneralService.ObtenerColoresSemaforo());

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
