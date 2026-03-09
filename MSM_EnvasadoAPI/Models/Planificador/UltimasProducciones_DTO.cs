using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Models.Planificador
{
    public class UltimasProducciones_DTO
    {
        public string IdLinea { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string IdProducto { get; set; }
    }
}
