using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Models.Planificador;
using MSM_EnvasadoAPI.Services.General;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.Planificador
{
    public interface IPlanificadorService
    {
        Configuracion_DTO ActualizarConfiguracion(Configuracion_DTO dto);
        bool ActualizarEstadosWOPlanificadasJDE(List<int> ids, List<string> idsJDE, int nuevoEstado, string actualizadoPor);
        bool ActualizaFechaExportacion_WOSecuenciadas(List<int> ids);
        bool ActualizarIdMES_WOSecuenciadas(Dictionary<int, string> datos, string actualizadoPor);
        bool ActualizarWOSecuenciadasMES(List<WOSecuenciadasMES_DTO> dtos);
        //bool BorrarWOSecuenciadaMES(int id);
        bool BorrarWOSecuenciadasMES(List<int> ids, string actualizadoPor);
        void CargarWOPlanificadasJDE(string idPlanta, DateTime fechaInicio, DateTime fechaFin);
        List<ExportarWO_DTO> ExportarWO(DateTime fechaInicio, DateTime fechaFin, string lineas, out List<string> wosModificadas);
        void GenerarInformePlanificacion(int semana, int anio, bool borrador, IGeneralService gService);
        bool InsertarWOSecuenciadasMES(List<WOSecuenciadasMES_DTO> dtos);
        List<Configuracion_DTO> ObtenerConfiguracion();
        InformePlanificacionExcel_DTO ObtenerInformePlanificacion(int semana, int anio, bool borrador );
        List<JustificacionExportacion_DTO> ObtenerJustificacionesExportacion(DateTime? fechaDesde, DateTime? fechaHasta);
        public void CrearJustificacionExportacion(JustificacionExportacion_DTO item);
        void ActualizarJustificacionExportacion(JustificacionExportacion_DTO item);
        void EliminarJustificacionExportacion(int id);
        List<WOPlanificadasJDE_DTO> ObtenerWOPlanificadasJDE();
        List<WOSecuenciadasMES_DTO> ObtenerWOSecuenciadasMES(DateTime fechaIni, DateTime fechaFin, string idLinea);        
        List<UltimasProducciones_DTO> ObtenerUltimasProduccionesLineas(DateTime fecha);
        List<ClaveValorInfo_DTO> ObtenerProductosSIGI();
        void ProcesarWOSecuenciadasMES(DateTime fechaInicio, DateTime fechaFin);


    }
}
