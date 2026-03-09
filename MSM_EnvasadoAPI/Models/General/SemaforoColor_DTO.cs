using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Models.General
{

    public enum SemaforoColor
    {
        VERDE,
        VERDE_OSCURO,
        AZUL,
        AMARILLO,
        GRIS,
        NARANJA,
        ROJO
    }

    public class SemaforoColor_DTO
    {
        public int Id { get; set; }
        public string Color { get; set; }
        public string Descripcion { get; set; }
    }
}
