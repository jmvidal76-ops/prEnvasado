using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Models.General
{
    public enum TipoEnumTipoTurno
    {
        MAÑANA,
        TARDE,
        NOCHE
    }

    public static class TipoEnumTipoTurnoExtensions
    {
        public static int GetId(this TipoEnumTipoTurno e)
        {
            switch (e)
            {
                case TipoEnumTipoTurno.MAÑANA:
                    return 1;
                case TipoEnumTipoTurno.TARDE:
                    return 2;
                case TipoEnumTipoTurno.NOCHE:
                    return 3;
                default:
                    return 0;
            }
        }

        public static TipoEnumTipoTurno GetEnumById(int id)
        {
            switch (id)
            {
                case 1:
                    return TipoEnumTipoTurno.MAÑANA;
                case 2:
                    return TipoEnumTipoTurno.TARDE;
                case 3:
                    return TipoEnumTipoTurno.NOCHE;
                default: 
                    return TipoEnumTipoTurno.MAÑANA;
            }
        }

        public static string GetAbbreviation(this TipoEnumTipoTurno e)
        {
            switch (e)
            {
                case TipoEnumTipoTurno.MAÑANA:
                    return "M";
                case TipoEnumTipoTurno.TARDE:
                    return "T";
                case TipoEnumTipoTurno.NOCHE:
                    return "N";
                default:
                    return "M";
            }
        }
    }
}
