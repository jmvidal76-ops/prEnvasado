using MSM_EnvasadoAPI.Models.Arranques;
using MSM_EnvasadoAPI.Services.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.Arranques
{
    public interface IArranquesService
    {
        List<Arranques_DTO> ObtenerArranquesFiltro(string idLinea, int idTipoTurno, DateTime fechaTurno, IGeneralService generalService);
    }
}
