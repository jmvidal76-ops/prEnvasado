using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Models.Smile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.Smile
{
    public interface ISmileService
    {
        List<SolicitudMision_DTO> ObtenerPeticionesMMPPSmile(DateTime fechaIni, DateTime fechaFin, string idLinea);
        List<SolicitudMision_DTO> ObtenerPeticionesMMPPSmilePorParametros(int idSolicitud, string SSCC, string idLinea, string idMaterial);
        List<SolicitudMisionCompletada_DTO> ObtenerSolicitudCompletadaSmile(int idSolicitud);
        bool ActualizarEstadoPeticionSmile(long idPeticion, int idEstadoSolicitud, string usuario);
        List<StockSmile_DTO> ObtenerStockMMPPSmile(string idProducto, string idLinea, string idMaterial, string idZona, bool agruparMMPP);
        bool CrearSolicitudSmile(SolicitudMision_DTO solicitud);
        bool EnviarSolicitudes();
        List<MaestroClaseSubClaseMMPPUbicacion_DTO> ObtenerDatosMaestroClaseSubClaseMMPPUbicacion(string idLinea);
        List<MaestroClaseSubClaseMMPPUbicacion_DTO> ObtenerDatosMaestroClaseSubClaseMMPPUbicacion(string idlinea, string idMaterial);
    }
}
