using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Services.NoConformidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.NoConformidad
{
    [Route("api/[controller]")]
    [ApiController]
    public class NoConformidadController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly INoConformidadService _noConformidadService;

        public NoConformidadController(IConfiguration configuration, INoConformidadService noConformidadService)
        {
            _configuration = configuration;
            _noConformidadService = noConformidadService;
        }

        /// <summary>
        /// Método que obtiene los datos de las no conformidades en las fechas especificadas
        /// </summary>
        /// <param name="fechaDesde"></param>
        /// <param name="fechaHasta"></param>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("NoConformidades")]
        [HttpGet]
        public JsonResult ObtenerNoConformidades(DateTime fechaDesde, DateTime fechaHasta)
        {
            var _result = _noConformidadService.ObtenerNoConformidades(fechaDesde, fechaHasta);

            return new JsonResult(_result);
        }
    }
}
