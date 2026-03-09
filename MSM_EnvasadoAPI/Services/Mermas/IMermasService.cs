using MSM_EnvasadoAPI.Models.Mermas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.Mermas
{
    public interface IMermasService
    {
        MermasExcel_DTO ObtenerMermasExcel(string idLinea, DateTime fechaInicio, DateTime fechaFin);
    }
}
