using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Models.General
{

    public class ParamsLinea_DTO
    {
        public static readonly Dictionary<string, float> VELOCIDAD_NOMINAL_MULTIPLICADOR = new Dictionary<string, float>()
        {
            { "MSM.ALOVERA.ENVASADO.AB09", 0.5f },
            { "MSM.ALOVERA.ENVASADO.AC09", 0.5f },
            { "MSM.SOLAN.ENVASADO.S209", 0.7f },
            { "MSM.SOLAN.ENVASADO.S509", 0.3f }
        };

        public string IdLinea { get; set; }
        public float VelocidadNominal { get; set; }
        public float OEE_Critico { get; set; }
        public float OEE_Objetivo { get; set; }

        public float VelocidadNominalLinea(string IdLinea)
        {
            if (VELOCIDAD_NOMINAL_MULTIPLICADOR.TryGetValue(IdLinea, out float valor))
            {
                return this.VelocidadNominal * valor;
            }

            return this.VelocidadNominal;
        }
    }
}
