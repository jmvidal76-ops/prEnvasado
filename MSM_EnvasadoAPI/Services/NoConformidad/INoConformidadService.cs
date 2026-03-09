using MSM_EnvasadoAPI.Models.NoConformidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.NoConformidad
{
    public interface INoConformidadService
    {
        List<NoConformidad_DTO> ObtenerNoConformidades(DateTime fechaDesde, DateTime fechaHasta);
    }
}
