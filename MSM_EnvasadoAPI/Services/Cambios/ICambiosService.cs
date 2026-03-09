using MSM_EnvasadoAPI.Models.Cambios;
using MSM_EnvasadoAPI.Services.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.Cambios
{
    public interface ICambiosService
    {
        List<Cambios_DTO> ObtenerCambiosFiltro(string idLinea, int idTipoTurno, DateTime fechaTurno, IGeneralService generalService);
    }
}
