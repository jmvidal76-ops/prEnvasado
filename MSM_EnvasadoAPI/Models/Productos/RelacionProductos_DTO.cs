using System;
using System.Collections.Generic;
using System.Linq;

namespace MSM_EnvasadoAPI.Models.Productos
{
    public class RelacionProductos_DTO
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public string UdMedida { get; set; }
        public double CPBPorPalet { get; set; }
        public double EnvasesPorPalet { get; set; }
        public decimal HectolitrosEnvase { get; set; }
    }
}

