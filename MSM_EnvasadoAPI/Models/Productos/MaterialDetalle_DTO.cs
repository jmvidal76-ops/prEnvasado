using System;
using System.Collections.Generic;
using System.Linq;

namespace MSM_EnvasadoAPI.Models.Productos
{
    public class MaterialDetalle_DTO
    {
        public string Linea { get; set; }
        public string IdMaterial { get; set; }
        public string NombreMaterial { get; set; }
        public decimal Cantidad { get; set; }
        public string UnidadMedida { get; set; }
    }
}

