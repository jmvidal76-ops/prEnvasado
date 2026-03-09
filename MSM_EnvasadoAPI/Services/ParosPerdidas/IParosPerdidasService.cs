using MSM_EnvasadoAPI.Models.ParosPerdidas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.ParosPerdidas
{
    public interface IParosPerdidasService
    {
        decimal ObtenerPorcentajeSinJustificar(int idTurno);
        List<ParosPerdidasRelevoTurno_DTO> ObtenerRelevoTurno(int idTurno, bool porDuracion);
    }
}
