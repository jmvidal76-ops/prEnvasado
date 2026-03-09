using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Models.Planificador
{
    public class Configuracion_DTO
    {
        public int Id { get; set; }
        public string Clave { get; set; }
        public string Valor { get; set; }
        public int Orden { get; set; }
        public string Tipo { get; set; }
    }
}
