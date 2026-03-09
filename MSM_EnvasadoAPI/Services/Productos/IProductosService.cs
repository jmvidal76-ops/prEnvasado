using MSM_EnvasadoAPI.Models.Productos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.Productos
{
    public interface IProductosService
    {
        List<RelacionProductos_DTO> ObtenerRelacionesEnvasesProductos();
        double ObtenerHectolitrosProducto(string producto);
        EnvasesCajasPaletProducto_DTO ObtenerEnvasesCajasPaletProducto(string producto);
        List<MaterialDetalle_DTO> ObtenerMaterialesProducto(string IdProducto);
    }
}
