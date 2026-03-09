using MSM_EnvasadoAPI.Models.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.General
{
    public interface IGeneralService
    {
        List<SemaforoColor_DTO> ObtenerColoresSemaforo();
        List<Color_DTO> ObtenerExcelMarcaColor();
        string ObtenerColorSemaforo(SemaforoColor color);
        string ObtenerEnlaceExterno(int idEnlace);
    }
}
