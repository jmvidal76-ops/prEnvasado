using MSM_EnvasadoAPI.Models.Envasado;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.Envasado
{
    public interface IEnvasadoService
    {
        Task<List<SolicitudEnvasadoMision_DTO>> ObtenerPeticionesMMPPEnvasado(DateTime fechaIni, DateTime fechaFin, string idLinea, CancellationToken ct);
        Task<List<StockEnvasado_DTO>> ObtenerStockMMPPEnvasado(string idProducto, string idLinea, string idMaterial, string idZona, bool agruparMMPP, CancellationToken ct);
        Task<bool> CrearSolicitudEnvasado(SolicitudEnvasadoMision_DTO solicitud, CancellationToken ct);
        Task<List<MaestroClasesUbicaciones_DTO>> ObtenerDatos_MaestroClasesUbicaciones(string idlinea, string idMaterial, CancellationToken ct);
    }
}
