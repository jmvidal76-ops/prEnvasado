using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Services.Productos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Controllers.Productos
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IProductosService _ProductosService;

        public ProductosController(IConfiguration configuration, IProductosService ProductosService)
        {
            _configuration = configuration;
            _ProductosService = ProductosService;
        }

        /// <summary>
        /// Método de prueba
        /// </summary>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("RelacionesEnvases")]
        [HttpGet]
        public JsonResult ObtenerRelacionesEnvasesProductos()
        {
            var _result = _ProductosService.ObtenerRelacionesEnvasesProductos();

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene los hectolitros del producto solicitado
        /// </summary>
        /// <param name="producto"></param>
        /// <returns>Los hectolitros del producto solicitado</returns>
        [Route("Hectolitros")]
        [HttpGet]
        public JsonResult ObtenerHectolitrosProducto(string producto)
        {
            var _result = _ProductosService.ObtenerHectolitrosProducto(producto);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene los envases y cajas por palet y el uom del producto solicitado
        /// </summary>
        /// <param name="producto"></param>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("EnvasesCajasPalet")]
        [HttpGet]
        public JsonResult ObtenerEnvasesCajasPaletProducto(string producto)
        {
            var _result = _ProductosService.ObtenerEnvasesCajasPaletProducto(producto);

            return new JsonResult(_result);
        }

        /// <summary>
        /// Método que obtiene los materiales necesarios para la elaboracion de un producto.
        /// </summary>
        /// <param name="IdProducto"></param>
        /// <returns>Lista con los datos solicitados</returns>
        [Route("ObtenerMaterialesProducto")]
        [HttpGet]
        public JsonResult ObtenerMaterialesProducto(string IdProducto)
        {
            var _result = _ProductosService.ObtenerMaterialesProducto(IdProducto);

            return new JsonResult(_result);
        }
    }
}