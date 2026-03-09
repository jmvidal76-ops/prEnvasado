using MSM_EnvasadoAPI.Models.Lotes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.Lotes
{
    public interface ILotesService
    {
        List<Lotes_DTO> ObtenerLotesMateriaPrima(string idWO);
    }
}
