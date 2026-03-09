using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Models.PropiedadesMMPP;
using MSM_EnvasadoAPI.Services.PropiedadesMMPP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.PropiedadesMMPP
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropiedadesMMPPController: ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IPropiedadesMMPPService _propiedadesMMPPService;

        public PropiedadesMMPPController(IConfiguration configuration, IPropiedadesMMPPService propiedadesMMPPService)
        {
            _configuration = configuration;
            _propiedadesMMPPService = propiedadesMMPPService;
        }

        /// <summary>
        /// Método que obtiene todos los códigos EAN y códigos de Material con todas sus propiedades estando la de Habilitar Propiedades activada
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ConPropiedades")]
        [HttpGet]
        public JsonResult ObtenerPropiedadesMMPPConPropiedades()
        {
            List<PropiedadesMMPP_DTO> _result = _propiedadesMMPPService.ObtenerPropiedadesMMPPConPropiedades();

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene todos los códigos EAN y códigos de Material que sólo tienen la propiedad Habilitar Propiedades activada
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("SoloConPropiedadInicial")]
        [HttpGet]
        public JsonResult ObtenerPropiedadesMMPPSoloConPropiedadInicial()
        {
            List<PropiedadesMMPP_DTO> _result = _propiedadesMMPPService.ObtenerPropiedadesMMPPSoloConPropiedadInicial();

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene todos los códigos EAN y códigos de Material que tienen la propiedad Habilitar Propiedades desactivada
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("SinPropiedades")]
        [HttpGet]
        public JsonResult ObtenerPropiedadesMMPPSinPropiedades()
        {
            List<PropiedadesMMPP_DTO> _result = _propiedadesMMPPService.ObtenerPropiedadesMMPPSinPropiedades();

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene las propiedades y sus valores del código EAN y código de Material solicitados
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("TiposValoresPorEANIdMaterial")]
        [HttpGet]
        public JsonResult ObtenerMMPPTiposValoresPorEANIdMaterial(string codigoEAN, string codigoMaterial)
        {
            List<PropiedadesMMPP_DTO> _result = _propiedadesMMPPService.ObtenerMMPPTiposValoresPorEANIdMaterial(codigoEAN, codigoMaterial);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene los tipos de propiedades de MMPP que hay
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("Tipos")]
        [HttpGet]
        public JsonResult ObtenerPropiedadesMMPPTipos()
        {
            List<ClaveValor_DTO> _result = _propiedadesMMPPService.ObtenerPropiedadesMMPPTipos();

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene los valores del tipo de propiedad solicitado
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ValoresPorTipo")]
        [HttpGet]
        public JsonResult ObtenerPropiedadesMMPPValoresPorTipo(int idTipoPropiedad)
        {
            List<ClaveValor_DTO> _result = _propiedadesMMPPService.ObtenerPropiedadesMMPPValoresPorTipo(idTipoPropiedad);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que crea una propiedad de MMPP
        /// </summary>
        /// <param name="propiedadesMMPP"></param>
        /// <returns>Devuelve true/false según si va bien o no</returns>
        [HttpPost]
        public IActionResult CrearPropiedadMMPP(List<PropiedadesMMPP_DTO> propiedadesMMPP)
        {
            bool _result = _propiedadesMMPPService.CrearPropiedadMMPP(propiedadesMMPP);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que edita una propiedad de MMPP
        /// </summary>
        /// <param name="propiedadesMMPP"></param>
        /// <returns>Devuelve true/false según si va bien o no</returns>
        [HttpPut]
        public JsonResult EditarPropiedadMMPP(PropiedadesMMPP_DTO propiedadesMMPP)
        {
            bool _result = _propiedadesMMPPService.EditarPropiedadMMPP(propiedadesMMPP);

            return new JsonResult(_result);
        }

        /// <summary>
        ///  Método que elimina una propiedad de MMPP
        /// </summary>
        /// <param name="idPropiedad"></param>
        /// <returns>Devuelve true/false según si va bien o no</returns>
        [HttpDelete]
        public JsonResult EliminarPropiedadMMPP(int idPropiedad)
        {
            bool _result = _propiedadesMMPPService.EliminarPropiedadMMPP(idPropiedad);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Elimina todas las propiedades del codigo EAN y codigo Material solicitados y pone el valor de la propiedad Habilitar Propiedades a 0
        /// </summary>
        /// <param name="datos"></param>
        /// <returns>Devuelve true/false según si va bien o no</returns>
        [Route("FijarSinPropiedades")]
        [HttpPut]
        public JsonResult FijarSinPropiedades(List<PropiedadesMMPP_DTO> datos)
        {
            bool _result = _propiedadesMMPPService.FijarSinPropiedades(datos);

            return new JsonResult(_result);
        }
    }
}
