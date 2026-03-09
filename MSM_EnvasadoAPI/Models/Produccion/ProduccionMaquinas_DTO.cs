using System;
using System.Collections.Generic;
using System.Linq;

namespace MSM_EnvasadoAPI.Models.Produccion
{
    public class ProduccionMaquinas_DTO
    {
        public string IdParticion { get; set; }
        public string IdProducto { get; set; }
        public string DescripcionProducto { get; set; }
        public double? OEE { get; set; }        
        public int CantidadProducida { get; set; }    
        public Maquina Maquina { get; set; }
    }

    public class Maquina
    {
        public string id { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public TipoMaquina tipo { get; set; }
    }

    public class TipoMaquina
    {
        public int id { get; set; }
        public string nombre { get; set; }
    }
}

