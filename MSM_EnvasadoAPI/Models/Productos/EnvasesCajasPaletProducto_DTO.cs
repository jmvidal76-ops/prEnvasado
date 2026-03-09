using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Models.Productos
{
    public class EnvasesCajasPaletProducto_DTO
    {
        public int EnvasesPorPalet { get; set; }
        public int CajasPorPalet { get; set; }
        public string UOM { get; set; }
    }
}
