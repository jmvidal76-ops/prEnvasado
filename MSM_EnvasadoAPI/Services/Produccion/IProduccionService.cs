using MSM_EnvasadoAPI.Models.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.Produccion
{
    public interface IProduccionService
    {
        List<ProduccionMaquinas_DTO> ObtenerProduccionMaquinasTurno(int idTurno);
    }
}
