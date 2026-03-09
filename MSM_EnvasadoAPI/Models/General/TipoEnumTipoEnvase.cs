using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Models.General
{
    public enum TipoEnumTipoEnvase
    {
        PALET,
        CAJA,
        ENVASE,
        HECTOLITROS
    }

    public static class TipoEnumTipoEnvaseExtensions
    {
        public static string GetNameForExcel(this TipoEnumTipoEnvase e)
        {
            switch (e)
            {
                case TipoEnumTipoEnvase.PALET:
                    return "Palés";
                case TipoEnumTipoEnvase.CAJA:
                    return "Cajas/Paquetes/Barriles";
                case TipoEnumTipoEnvase.ENVASE:
                    return "Envases";
                case TipoEnumTipoEnvase.HECTOLITROS:
                    return "HLS";
                default:
                    return "";
            }
        }
    }
}
