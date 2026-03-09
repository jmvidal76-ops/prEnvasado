using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Models.PropiedadesMMPP
{
    public class PropiedadesMMPP_DTO
    {
        public int IdPropiedad { get; set; }
        public string CodigoEAN { get; set; }
        public string CodigoMaterial { get; set; }
        public string DescripcionMaterial { get; set; }
        public string DescripcionPropiedad { get; set; }
        public string Valor { get; set; }
        public string UnidadMedida { get; set; }
        public int IdProveedor { get; set; }
        public string DescripcionProveedor { get; set; }
    }
}
